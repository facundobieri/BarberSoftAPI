using Domain.Entities;
using Domain.Enum;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<User?> GetByUsernameAsync(string name);
        Task<User?> GetByEmailAsync(string email);

        // Usuarios cuyo rol está en la lista (filtrados en la base).
        Task<IEnumerable<User>> GetByRolesAsync(params UserRole[] roles);

        Task<int> CountByRoleAsync(UserRole role);
    }
}