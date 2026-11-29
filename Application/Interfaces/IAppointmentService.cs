using Application.DTOs;

namespace Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAsync();

        Task<AppointmentDto?> GetByIdAsync(int id);

        Task<AppointmentDto> CreateAsync(CreateAppointmentRequest request);

        Task<AppointmentDto?> UpdateAsync(int id, UpdateAppointmentRequest request);

        Task<AppointmentDto?> ChangeStatusAsync(int id, ChangeAppointmentStatusRequest request);

        Task<AppointmentDto?> RegisterPaymentAsync(int id, RegisterPaymentRequest request);

        Task<bool> DeleteAsync(int id);
    }
}