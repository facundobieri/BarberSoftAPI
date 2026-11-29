using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Application.Mappings;
using Domain.Entities;

namespace Application.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repository;
        private readonly IAppointmentRepository _appointmentRepository;

        public ClientService(IClientRepository repository, IAppointmentRepository appointmentRepository)
        {
            _repository = repository;
            _appointmentRepository = appointmentRepository;
        }

        // Sin nombre devuelve todos; con nombre, los que lo contienen.
        public async Task<IEnumerable<ClientDto>> GetAllAsync(string? name)
        {
            var clients = string.IsNullOrWhiteSpace(name)
                ? await _repository.GetAllAsync()
                : await _repository.SearchByNameAsync(name);

            return clients.Select(c => c.MapToDto()).ToList();
        }

        public async Task<ClientDto> GetByIdAsync(int id)
        {
            var client = await GetClientOrThrowAsync(id);
            return client.MapToDto();
        }

        // Puede haber clientes con el mismo nombre: no se valida que sea único.
        public async Task<ClientDto> CreateClientAsync(CreateClientRequest request)
        {
            var client = request.MapToEntity();
            await _repository.AddAsync(client);
            await _repository.SaveChangesAsync();
            return client.MapToDto();
        }

        public async Task<ClientDto> UpdateClientAsync(int id, UpdateClientRequest request)
        {
            var client = await GetClientOrThrowAsync(id);

            request.UpdateFromRequest(client);
            _repository.Update(client);
            await _repository.SaveChangesAsync();
            return client.MapToDto();
        }

        public async Task DeleteClientAsync(int id)
        {
            var client = await GetClientOrThrowAsync(id);

            if (await _appointmentRepository.AnyAsync(a => a.ClientId == id))
                throw new BusinessRuleException("The client has appointments and cannot be deleted.");

            _repository.Delete(client);
            await _repository.SaveChangesAsync();
        }

        private async Task<Client> GetClientOrThrowAsync(int id)
        {
            var client = await _repository.GetByIdAsync(id);

            if (client == null)
                throw new NotFoundException("Client not found.");

            return client;
        }
    }
}
