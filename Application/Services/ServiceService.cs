using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Application.Mappings;
using Domain.Entities;

namespace Application.Services
{
    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _repository;
        private readonly IAppointmentRepository _appointmentRepository;

        public ServiceService(IServiceRepository repository, IAppointmentRepository appointmentRepository)
        {
            _repository = repository;
            _appointmentRepository = appointmentRepository;
        }

        public async Task<IEnumerable<ServiceDto>> GetAllAsync()
        {
            var services = await _repository.GetAllAsync();
            return services.Select(s => s.MapToDto()).ToList();
        }

        public async Task<ServiceDto> GetByIdAsync(int id)
        {
            var service = await GetServiceOrThrowAsync(id);
            return service.MapToDto();
        }

        public async Task<ServiceDto> CreateAsync(CreateServiceRequest request)
        {
            var existing = await _repository.GetByNameAsync(request.Name);
            if (existing != null) throw new BusinessRuleException("A service with that name already exists.");

            var service = request.MapToEntity();
            await _repository.AddAsync(service);
            await _repository.SaveChangesAsync();
            return service.MapToDto();
        }

        public async Task<ServiceDto> UpdateAsync(int id, UpdateServiceRequest request)
        {
            var service = await GetServiceOrThrowAsync(id);

            request.UpdateFromRequest(service);
            _repository.Update(service);
            await _repository.SaveChangesAsync();
            return service.MapToDto();
        }

        // Un servicio con turnos no se borra (perdería el historial); se puede desactivar con isActive = false.
        public async Task DeleteAsync(int id)
        {
            var service = await GetServiceOrThrowAsync(id);

            if (await _appointmentRepository.AnyAsync(a => a.ServiceId == id))
                throw new BusinessRuleException("The service has appointments and cannot be deleted. Deactivate it instead.");

            _repository.Delete(service);
            await _repository.SaveChangesAsync();
        }

        private async Task<Service> GetServiceOrThrowAsync(int id)
        {
            var service = await _repository.GetByIdAsync(id);

            if (service == null)
                throw new NotFoundException("Service not found.");

            return service;
        }
    }
}
