using Application.DTOs;

namespace Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAsync(int userId, bool isBarber);

        Task<AppointmentDto> GetByIdAsync(int id, int userId, bool isBarber);

        Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request);

        Task<AppointmentDto> UpdateAsync(int id, UpdateAppointmentRequest request);

        Task<AppointmentDto> ChangeStatusAsync(int id, ChangeAppointmentStatusRequest request, int userId, bool isBarber);

        Task<AppointmentDto> RegisterPaymentAsync(int id, RegisterPaymentRequest request);

        Task DeleteAsync(int id);
    }
}
