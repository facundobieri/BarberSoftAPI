using Application.DTOs;
using Domain.Entities;

namespace Application.Mappings
{
    public static class ServiceMapping
    {
        public static ServiceDto MapToDto(this Service service) => new ServiceDto
        {
            Id = service.Id,
            Name = service.Name,
            Price = service.Price,
            DurationInMinutes = service.DurationInMinutes,
            IsActive = service.IsActive
        };

        public static Service MapToEntity(this ServiceRequest request) => new Service
        {
            Name = request.Name,
            Price = request.Price,
            DurationInMinutes = request.DurationInMinutes,
            IsActive = request.IsActive
        };

        public static void UpdateFromRequest(this ServiceRequest request, Service service)
        {
            service.Name = request.Name;
            service.Price = request.Price;
            service.DurationInMinutes = request.DurationInMinutes;
            service.IsActive = request.IsActive;
        }
    }
}
