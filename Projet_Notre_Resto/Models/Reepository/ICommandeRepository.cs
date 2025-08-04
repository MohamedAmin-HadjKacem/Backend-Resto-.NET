using Projet_Notre_Resto.Models;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Projet_Notre_Resto.Models.Reepository
{
    public interface ICommandeRepository
    {
        Task<IEnumerable<Commande>> GetAllAsync();
        Task<Commande> GetByIdAsync(int id);
        Task<IEnumerable<Commande>> FindAsync(Expression<Func<Commande, bool>> predicate);
        Task AddAsync(Commande commande);
        Task UpdateAsync(Commande commande);
        Task DeleteAsync(int id);
    }
}
