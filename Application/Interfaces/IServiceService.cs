using Application.DTOs;

namespace Application.Interfaces
{
    public interface IServiceService
    {
        Task<IEnumerable<ServiceDto>> GetAllAsync();
        Task<ServiceDto> GetByIdAsync(int id);
        Task<ServiceDto> CreateAsync(CreateServiceRequest request);
        Task<ServiceDto> UpdateAsync(int id, UpdateServiceRequest request);
        Task DeleteAsync(int id);
    }
}
