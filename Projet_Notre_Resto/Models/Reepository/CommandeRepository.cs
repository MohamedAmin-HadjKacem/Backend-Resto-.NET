using Microsoft.EntityFrameworkCore;
using Projet_Notre_Resto.Models.Reepository;
using Projet_Notre_Resto.Models;
using System.Linq.Expressions;
using MonResto.Data;

namespace Projet_Notre_Resto.Repositories
{
    public class CommandeRepository : ICommandeRepository
    {
        private readonly ProjetContext _context;
        private readonly DbSet<Commande> _dbSet;

        public CommandeRepository(ProjetContext context)
        {
            _context = context;
            _dbSet = context.Set<Commande>();
        }

        public async Task<IEnumerable<Commande>> GetAllAsync()
        {
            return await _dbSet.Include(c => c.Client).ToListAsync();
        }

        public async Task<Commande> GetByIdAsync(int id)
        {
            return await _dbSet.Include(c => c.Client).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Commande>> FindAsync(Expression<Func<Commande, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task AddAsync(Commande commande)
        {
            await _dbSet.AddAsync(commande);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Commande commande)
        {
            _dbSet.Attach(commande);
            _context.Entry(commande).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var commande = await GetByIdAsync(id);
            if (commande != null)
            {
                _dbSet.Remove(commande);
                await _context.SaveChangesAsync();
            }
        }
    }
}
