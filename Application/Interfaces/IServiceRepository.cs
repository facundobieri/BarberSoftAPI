using Domain.Entities;

namespace Application.Interfaces
{
    public interface IServiceRepository : IBaseRepository<Service>
    {
        Task<Service?> GetByNameAsync(string name);
    }
}
