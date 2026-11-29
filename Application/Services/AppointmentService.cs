using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Application.Mappings;
using Domain.Entities;
using Domain.Enum;

namespace Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        // Cambios de estado que se pueden pedir a mano. "En curso" no está: es automático por horario.
        // InProgress figura como origen solo por compatibilidad con turnos guardados con ese estado.
        private static readonly Dictionary<AppointmentStatus, AppointmentStatus[]> AllowedTransitions = new()
        {
            [AppointmentStatus.Scheduled] = [AppointmentStatus.Completed, AppointmentStatus.Cancelled],
            [AppointmentStatus.InProgress] = [AppointmentStatus.Completed, AppointmentStatus.Cancelled],
        };

        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IServiceRepository _serviceRepository;
        private readonly IUserRepository _userRepository;

        public AppointmentService(
            IAppointmentRepository appointmentRepository,
            IClientRepository clientRepository,
            IServiceRepository serviceRepository,
            IUserRepository userRepository)
        {
            _appointmentRepository = appointmentRepository;
            _clientRepository = clientRepository;
            _serviceRepository = serviceRepository;
            _userRepository = userRepository;
        }

        // Un barbero solo ve sus turnos; Admin y SysAdmin ven todos.
        public async Task<IEnumerable<AppointmentDto>> GetAllAsync(int userId, bool isBarber)
        {
            var appointments = isBarber
                ? await _appointmentRepository.GetByBarberAsync(userId)
                : await _appointmentRepository.GetAllAsync();

            return appointments.Select(a => a.MapToDto()).ToList();
        }

        public async Task<AppointmentDto> GetByIdAsync(int id, int userId, bool isBarber)
        {
            var appointment = await GetAppointmentOrThrowAsync(id);

            EnsureBarberOwnsAppointment(appointment, userId, isBarber);

            return appointment.MapToDto();
        }

        // Un barbero crea turnos solo para él; Admin y SysAdmin eligen el barbero.
        public async Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request, int userId, bool isBarber)
        {
            var barberId = ResolveBarberId(request.UserId, userId, isBarber);

            var (service, end) = await ValidateScheduleAsync(request.ClientId, request.ServiceId, barberId, request.Start);

            var appointment = new Appointment
            {
                ClientId = request.ClientId,
                ServiceId = request.ServiceId,
                UserId = barberId,
                Start = request.Start,
                End = end,
                TotalAmount = service.Price,
                Status = AppointmentStatus.Scheduled
            };

            await _appointmentRepository.AddAsync(appointment);
            await _appointmentRepository.SaveChangesAsync();

            return appointment.MapToDto();
        }

        // Reprogramar: solo turnos agendados. Un barbero solo los suyos y sin pasarlos a otro barbero.
        public async Task<AppointmentDto> UpdateAsync(int id, UpdateAppointmentRequest request, int userId, bool isBarber)
        {
            var appointment = await GetAppointmentOrThrowAsync(id);

            EnsureBarberOwnsAppointment(appointment, userId, isBarber);

            if (appointment.Status != AppointmentStatus.Scheduled)
                throw new BusinessRuleException("Only scheduled appointments can be rescheduled.");

            var barberId = ResolveBarberId(request.UserId, userId, isBarber);

            var (service, end) = await ValidateScheduleAsync(
                request.ClientId, request.ServiceId, barberId, request.Start, excludeAppointmentId: id);

            appointment.ClientId = request.ClientId;
            appointment.ServiceId = request.ServiceId;
            appointment.UserId = barberId;
            appointment.Start = request.Start;
            appointment.End = end;
            appointment.TotalAmount = service.Price;

            await _appointmentRepository.SaveChangesAsync();

            return appointment.MapToDto();
        }

        // Completar (y cobrar) o cancelar. Completar registra el cobro del monto del servicio.
        public async Task<AppointmentDto> ChangeStatusAsync(int id, ChangeAppointmentStatusRequest request, int userId, bool isBarber)
        {
            var appointment = await GetAppointmentOrThrowAsync(id);

            EnsureBarberOwnsAppointment(appointment, userId, isBarber);

            var newStatus = request.Status!.Value;

            if (newStatus == AppointmentStatus.InProgress)
                throw new BusinessRuleException("The in-progress status is set automatically during the appointment time.");

            var isValidTransition = AllowedTransitions.TryGetValue(appointment.Status, out var allowed)
                && allowed.Contains(newStatus);

            if (!isValidTransition)
                throw new BusinessRuleException($"Cannot change the appointment status from {appointment.Status} to {newStatus}.");

            if (newStatus == AppointmentStatus.Completed)
            {
                if (DateTime.Now < appointment.Start)
                    throw new BusinessRuleException("An appointment cannot be completed before it starts.");

                appointment.PaymentDate = DateTime.Now;
            }

            appointment.Status = newStatus;

            await _appointmentRepository.SaveChangesAsync();

            return appointment.MapToDto();
        }

        // Eliminar: solo turnos cancelados o agendados que todavía no empezaron (cargados por error).
        public async Task DeleteAsync(int id)
        {
            var appointment = await GetAppointmentOrThrowAsync(id);

            var canDelete = appointment.Status == AppointmentStatus.Cancelled
                || (appointment.Status == AppointmentStatus.Scheduled && DateTime.Now < appointment.Start);

            if (!canDelete)
                throw new BusinessRuleException("Only cancelled appointments or scheduled ones that have not started can be deleted.");

            _appointmentRepository.Delete(appointment);

            await _appointmentRepository.SaveChangesAsync();
        }

        private async Task<Appointment> GetAppointmentOrThrowAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);

            if (appointment == null)
                throw new NotFoundException("Appointment not found.");

            return appointment;
        }

        // A un barbero, un turno ajeno se le responde como inexistente (404) para no revelar que existe.
        private static void EnsureBarberOwnsAppointment(Appointment appointment, int userId, bool isBarber)
        {
            if (isBarber && appointment.UserId != userId)
                throw new NotFoundException("Appointment not found.");
        }

        // El barbero del turno: el propio usuario si es barbero; el que se eligió si es Admin o SysAdmin.
        private static int ResolveBarberId(int? requestedBarberId, int userId, bool isBarber)
        {
            if (isBarber)
                return userId;

            if (requestedBarberId == null)
                throw new BusinessRuleException("The barber (userId) is required.");

            return requestedBarberId.Value;
        }

        // Reglas comunes a crear y reprogramar. Devuelve el servicio (para el precio) y la hora de fin.
        private async Task<(Service Service, DateTime End)> ValidateScheduleAsync(
            int clientId, int serviceId, int barberId, DateTime start, int? excludeAppointmentId = null)
        {
            if (start == default)
                throw new BusinessRuleException("The appointment start date and time are required.");

            if (start <= DateTime.Now)
                throw new BusinessRuleException("Appointments cannot be booked in the past.");

            var service = await ValidateReferencesAsync(clientId, serviceId, barberId);

            var end = start.AddMinutes(service.DurationInMinutes);

            ValidateBusinessHours(start, end);

            var hasOverlap = await _appointmentRepository
                .HasOverlappingAppointmentAsync(barberId, start, end, excludeAppointmentId);

            if (hasOverlap)
                throw new BusinessRuleException("The barber already has an appointment at that time.");

            return (service, end);
        }

        private static void ValidateBusinessHours(DateTime start, DateTime end)
        {
            var openingTime = new TimeSpan(9, 0, 0);
            var closingTime = new TimeSpan(19, 0, 0);

            if (start.DayOfWeek == DayOfWeek.Sunday)
                throw new BusinessRuleException("The barbershop is closed on Sundays.");

            if (start.TimeOfDay < openingTime ||
                end.TimeOfDay > closingTime ||
                start.Date != end.Date)
            {
                throw new BusinessRuleException("Appointments must start and end within business hours (09:00 to 19:00) on the same day.");
            }
        }

        private async Task<Service> ValidateReferencesAsync(int clientId, int serviceId, int userId)
        {
            var client = await _clientRepository.GetByIdAsync(clientId);

            if (client == null)
                throw new BusinessRuleException("Client not found.");

            var service = await _serviceRepository.GetByIdAsync(serviceId);

            if (service == null || !service.IsActive)
                throw new BusinessRuleException("The service does not exist or is inactive.");

            if (service.DurationInMinutes <= 0 || service.Price < 0)
                throw new BusinessRuleException("The service has an invalid duration or price.");

            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null || user.Role != UserRole.Barber)
                throw new BusinessRuleException("The assigned user must have the Barber role.");

            return service;
        }
    }
}
