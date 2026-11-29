using Domain.Entities;

namespace Application.Interfaces
{
    public interface IAppointmentRepository : IBaseRepository<Appointment>
    {
        // Checks for conflicting bookings and can exclude the appointment being rescheduled.
        Task<bool> HasOverlappingAppointmentAsync(
            int userId,
            DateTime start,
            DateTime end,
            int? excludeAppointmentId = null
        );
    }
}