using System.Linq.Expressions;

namespace Application.Interfaces
{
    public interface IBaseRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task SaveChangesAsync();

        // ¿Existe alguna fila que cumpla la condición? Se resuelve en la base (SELECT EXISTS).
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    }
}
