using System.Collections.Generic;
using System.Threading.Tasks;

namespace Projet_Notre_Resto.Repositories
{
    public interface CommandeArticleIRepository<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
    }
}