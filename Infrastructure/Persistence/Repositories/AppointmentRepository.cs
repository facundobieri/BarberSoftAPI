using Application.Interfaces;
using Domain.Entities;
using Domain.Enum;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class AppointmentRepository : BaseRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(BarberSoftDbContext context) : base(context) { }

        public async Task<IEnumerable<Appointment>> GetByBarberAsync(int userId) =>
            await _dbSet
                .Where(a => a.UserId == userId)
                .ToListAsync();

        public async Task<bool> HasOverlappingAppointmentAsync(
            int userId,
            DateTime start,
            DateTime end,
            int? excludeAppointmentId = null)
        {
            return await _dbSet.AnyAsync(a =>
                a.UserId == userId &&
                a.Status != AppointmentStatus.Cancelled &&
                a.Start < end &&
                a.End > start &&
                (excludeAppointmentId == null || a.Id != excludeAppointmentId)
            );
        }
    }
}