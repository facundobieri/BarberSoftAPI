using Application.DTOs;

namespace Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAsync(int userId, bool isBarber);

        Task<AppointmentDto> GetByIdAsync(int id, int userId, bool isBarber);

        Task<AppointmentDto> CreateAsync(AppointmentRequest request, int userId, bool isBarber);

        Task<AppointmentDto> UpdateAsync(int id, AppointmentRequest request, int userId, bool isBarber);

        Task<AppointmentDto> ChangeStatusAsync(int id, ChangeAppointmentStatusRequest request, int userId, bool isBarber);

        Task DeleteAsync(int id);
    }
}
