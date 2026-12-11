using Application.DTOs;

namespace Application.Interfaces
{
    public interface IClientService
    {
        Task<IEnumerable<ClientDto>> GetAllAsync(string? name);
        Task<ClientDto> GetByIdAsync(int id);
        Task<ClientDto> CreateClientAsync(ClientRequest request);
        Task<ClientDto> UpdateClientAsync(int id, ClientRequest request);
        Task DeleteClientAsync(int id);
    }
}
