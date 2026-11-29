using Domain.Entities;

namespace Application.Interfaces
{
    public interface IClientRepository : IBaseRepository<Client>
    {
        // Clientes cuyo nombre contiene el texto (puede haber varios con el mismo nombre).
        Task<IEnumerable<Client>> SearchByNameAsync(string name);
    }
}
