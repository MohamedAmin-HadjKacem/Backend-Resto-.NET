using Projet_Notre_Resto.Models;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Projet_Notre_Resto.Models.Reepository
{
    public interface ICategorieRepository
    {
        Task<IEnumerable<Categorie>> GetAllAsync();
        Task<Categorie> GetByIdAsync(int id);
        Task<IEnumerable<Categorie>> FindAsync(Expression<Func<Categorie, bool>> predicate);
        Task AddAsync(Categorie categorie);
        Task UpdateAsync(Categorie categorie);
        Task DeleteAsync(int id);
    }
}
