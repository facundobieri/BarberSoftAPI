using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class ClientRepository : BaseRepository<Client>, IClientRepository
    {
        public ClientRepository(BarberSoftDbContext context) : base(context) { }

        public async Task<IEnumerable<Client>> SearchByNameAsync(string name) =>
            await _dbSet
                .Where(c => c.Name.ToLower().Contains(name.Trim().ToLower()))
                .ToListAsync();
    }
}
