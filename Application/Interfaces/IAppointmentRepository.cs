using Domain.Entities;

namespace Application.Interfaces
{
    public interface IAppointmentRepository : IBaseRepository<Appointment>
    {
        // Turnos asignados a un barbero (filtrados en la base).
        Task<IEnumerable<Appointment>> GetByBarberAsync(int userId);

        // Checks for conflicting bookings and can exclude the appointment being rescheduled.
        Task<bool> HasOverlappingAppointmentAsync(
            int userId,
            DateTime start,
            DateTime end,
            int? excludeAppointmentId = null
        );
    }
}