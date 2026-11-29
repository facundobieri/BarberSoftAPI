using Application.DTOs;
using Application.Interfaces;
using Application.Mappings;
using Domain.Entities;
using Domain.Enum;

namespace Application.Services
{
    public class AppointmentService : IAppointmentService
    {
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

        public async Task<IEnumerable<AppointmentDto>> GetAllAsync()
        {
            var appointments = await _appointmentRepository.GetAllAsync();

            return appointments.Select(a => a.MapToDto()).ToList();
        }

        public async Task<AppointmentDto?> GetByIdAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);

            if (appointment == null)
                return null;

            return appointment.MapToDto();
        }

        public async Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request)
        {
            if (request.Start == default)
                throw new InvalidOperationException("The appointment start date and time are required.");

            if (request.Start <= DateTime.Now)
            {
                throw new InvalidOperationException("Appointments cannot be booked in the past.");
            }

            var service = await ValidateReferencesAsync(
                request.ClientId,
                request.ServiceId,
                request.UserId
            );

            var end = request.Start.AddMinutes(service.DurationInMinutes);

            ValidateBusinessHours(request.Start, end);

            var hasOverlap = await _appointmentRepository
                .HasOverlappingAppointmentAsync(
                    request.UserId,
                    request.Start,
                    end
                );

            if (hasOverlap)
                throw new InvalidOperationException("The barber already has an appointment at that time.");

            var appointment = new Appointment
            {
                ClientId = request.ClientId,
                ServiceId = request.ServiceId,
                UserId = request.UserId,
                Start = request.Start,
                End = end,
                TotalAmount = service.Price,
                Status = AppointmentStatus.Scheduled,
                IsPaid = false
            };

            await _appointmentRepository.AddAsync(appointment);
            await _appointmentRepository.SaveChangesAsync();

            return appointment.MapToDto();
        }

        private static void ValidateBusinessHours(DateTime start, DateTime end)
        {
            var openingTime = new TimeSpan(9, 0, 0);
            var closingTime = new TimeSpan(19, 0, 0);

            if (start.DayOfWeek == DayOfWeek.Sunday)
            {
                throw new InvalidOperationException("The barbershop is closed on Sundays.");
            }

            if (start.TimeOfDay < openingTime ||
                end.TimeOfDay > closingTime ||
                start.Date != end.Date)
            {
                throw new InvalidOperationException("Appointments must start and end within business hours (09:00 to 19:00) on the same day.");
            }
        }

        public async Task<AppointmentDto?> UpdateAsync(int id, UpdateAppointmentRequest request)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);

            if (appointment == null)
                return null;

            if (appointment.Status != AppointmentStatus.Scheduled || appointment.IsPaid)
            {
                throw new InvalidOperationException("Paid, completed, or cancelled appointments cannot be updated.");
            }

            if (request.Start <= DateTime.Now)
            {
                throw new InvalidOperationException("Appointments cannot be rescheduled to a time in the past.");
            }

            if (request.Start == default)
                throw new InvalidOperationException("The appointment start date and time are required.");

            var service = await ValidateReferencesAsync(
                request.ClientId,
                request.ServiceId,
                request.UserId
            );

            var end = request.Start.AddMinutes(service.DurationInMinutes);

            ValidateBusinessHours(request.Start, end);

            var hasOverlap = await _appointmentRepository
                .HasOverlappingAppointmentAsync(
                    request.UserId,
                    request.Start,
                    end,
                    id
                );

            if (hasOverlap)
                throw new InvalidOperationException("The barber already has an appointment at that time.");

            appointment.ClientId = request.ClientId;
            appointment.ServiceId = request.ServiceId;
            appointment.UserId = request.UserId;
            appointment.Start = request.Start;
            appointment.End = end;
            appointment.TotalAmount = service.Price;

            await _appointmentRepository.SaveChangesAsync();

            return appointment.MapToDto();
        }

        public async Task<AppointmentDto?> ChangeStatusAsync(int id, ChangeAppointmentStatusRequest request)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);

            if (appointment == null)
                return null;

            if (request.Status == null)
                throw new InvalidOperationException("The appointment status is required.");

            var newStatus = request.Status.Value;

            bool validTransition =
                (appointment.Status == AppointmentStatus.Scheduled && (newStatus == AppointmentStatus.InProgress || newStatus == AppointmentStatus.Cancelled))
                ||
                (appointment.Status == AppointmentStatus.InProgress && newStatus == AppointmentStatus.Completed);

            if (!validTransition)
                throw new InvalidOperationException($"Cannot change the appointment status from {appointment.Status} to {newStatus}.");

            appointment.Status = newStatus;

            await _appointmentRepository.SaveChangesAsync();

            return appointment.MapToDto();
        }

        public async Task<AppointmentDto?> RegisterPaymentAsync(int id, RegisterPaymentRequest request)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);

            if (appointment == null)
                return null;

            if (appointment.Status != AppointmentStatus.Completed)
            {
                throw new InvalidOperationException("Payments can only be recorded for completed appointments.");
            }

            if (appointment.IsPaid)
            {
                throw new InvalidOperationException("This appointment has already been paid.");
            }

            var paymentMethod = request.PaymentMethod?.Trim().ToLowerInvariant();

            string method = paymentMethod switch
            {
                "efectivo" => "Efectivo",
                "transferencia" => "Transferencia",
                "tarjeta" => "Tarjeta",
                _ => throw new InvalidOperationException(
                    "The payment method must be Efectivo, Transferencia, or Tarjeta."
                )
            };

            appointment.IsPaid = true;
            appointment.PaymentMethod = method;
            appointment.PaymentDate = DateTime.UtcNow;

            await _appointmentRepository.SaveChangesAsync();

            return appointment.MapToDto();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);

            if (appointment == null)
                return false;

            if (appointment.IsPaid || appointment.Status == AppointmentStatus.Completed)
            {
                throw new InvalidOperationException("Paid or completed appointments cannot be deleted.");
            }

            _appointmentRepository.Delete(appointment);

            await _appointmentRepository.SaveChangesAsync();

            return true;
        }

        private async Task<Service> ValidateReferencesAsync(int clientId, int serviceId, int userId)
        {
            var client = await _clientRepository.GetByIdAsync(clientId);

            if (client == null)
                throw new InvalidOperationException("Client not found.");

            var service = await _serviceRepository.GetByIdAsync(serviceId);

            if (service == null || !service.IsActive)
                throw new InvalidOperationException("The service does not exist or is inactive.");

            if (service.DurationInMinutes <= 0 || service.Price < 0)
                throw new InvalidOperationException("The service has an invalid duration or price.");

            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null || user.Role != UserRole.Barber)
                throw new InvalidOperationException("The assigned user must have the Barber role.");

            return service;
        }
    }
}