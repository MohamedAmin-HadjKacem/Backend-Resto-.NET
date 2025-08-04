using Microsoft.EntityFrameworkCore;
using Projet_Notre_Resto.Models.Reepository;
using Projet_Notre_Resto.Models;

using System.Linq.Expressions;
using MonResto.Data;

namespace Projet_Notre_Resto.Repositories
{
    public class CategorieRepository : ICategorieRepository
    {
        private readonly ProjetContext _context;
        private readonly DbSet<Categorie> _dbSet;

        public CategorieRepository(ProjetContext context)
        {
            _context = context;
            _dbSet = context.Set<Categorie>();
        }

        public async Task<IEnumerable<Categorie>> GetAllAsync()
        {
            return await _dbSet.Include(c => c.Articles).ToListAsync();
        }

        public async Task<Categorie> GetByIdAsync(int id)
        {
            return await _dbSet.Include(c => c.Articles).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Categorie>> FindAsync(Expression<Func<Categorie, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task AddAsync(Categorie categorie)
        {
            await _dbSet.AddAsync(categorie);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Categorie categorie)
        {
            _dbSet.Attach(categorie);
            _context.Entry(categorie).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var categorie = await GetByIdAsync(id);
            if (categorie != null)
            {
                _dbSet.Remove(categorie);
                await _context.SaveChangesAsync();
            }
        }
    }
}
