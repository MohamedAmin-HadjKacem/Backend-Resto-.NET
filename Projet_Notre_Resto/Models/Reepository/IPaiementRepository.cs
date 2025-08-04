using Projet_Notre_Resto.Models;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Projet_Notre_Resto.Models.Reepository
{
    public interface IPaiementRepository
    {
        Task<IEnumerable<Paiement>> GetAllAsync();
        Task<Paiement> GetByIdAsync(int id);
        Task<IEnumerable<Paiement>> FindAsync(Expression<Func<Paiement, bool>> predicate);
        Task AddAsync(Paiement paiement);
        Task UpdateAsync(Paiement paiement);
        Task DeleteAsync(int id);
    }
}
