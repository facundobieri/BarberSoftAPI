using Application.DTOs;

namespace Application.Interfaces
{
    public interface IServiceService
    {
        Task<IEnumerable<ServiceDto>> GetAllAsync();
        Task<ServiceDto> GetByIdAsync(int id);
        Task<ServiceDto> CreateAsync(ServiceRequest request);
        Task<ServiceDto> UpdateAsync(int id, ServiceRequest request);
        Task DeleteAsync(int id);
    }
}
