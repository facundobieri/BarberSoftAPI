using Application.DTOs;

namespace Application.Interfaces
{
    public interface IClientService
    {
        Task<IEnumerable<ClientDto>> GetAllAsync(string? name);
        Task<ClientDto> GetByIdAsync(int id);
        Task<ClientDto> CreateClientAsync(CreateClientRequest request);
        Task<ClientDto> UpdateClientAsync(int id, UpdateClientRequest request);
        Task DeleteClientAsync(int id);
    }
}
