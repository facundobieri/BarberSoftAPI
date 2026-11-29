using Application.Interfaces;
using Domain.Entities;
using Domain.Enum;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(BarberSoftDbContext context) : base(context) { }
        // Compara sin distinguir mayúsculas ni espacios en los extremos ("pepito " = "Pepito").
        public async Task<User?> GetByUsernameAsync(string name) =>
            await _dbSet.FirstOrDefaultAsync(u => u.Name.Trim().ToLower() == name.Trim().ToLower());

        public async Task<User?> GetByEmailAsync(string email) =>
            await _dbSet.FirstOrDefaultAsync(u => u.Email == email);

        public async Task<IEnumerable<User>> GetByRolesAsync(params UserRole[] roles) =>
            await _dbSet
                .Where(u => roles.Contains(u.Role))
                .ToListAsync();

        public async Task<int> CountByRoleAsync(UserRole role) =>
            await _dbSet.CountAsync(u => u.Role == role);
    }
}
