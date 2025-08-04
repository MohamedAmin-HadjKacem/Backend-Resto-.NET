using Microsoft.EntityFrameworkCore;
using MonResto.Data;
using Projet_Notre_Resto.Models;
using Projet_Notre_Resto.Models.Reepository;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Projet_Notre_Resto.Repositories
{
    public class PaiementRepository : IPaiementRepository
    {
        private readonly ProjetContext _context;
        private readonly DbSet<Paiement> _dbSet;

        public PaiementRepository(ProjetContext context)
        {
            _context = context;
            _dbSet = context.Set<Paiement>();
        }

        public async Task<IEnumerable<Paiement>> GetAllAsync()
        {
            return await _dbSet.Include(p => p.Commande).ToListAsync();
        }

        public async Task<Paiement> GetByIdAsync(int id)
        {
            return await _dbSet.Include(p => p.Commande).FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Paiement>> FindAsync(Expression<Func<Paiement, bool>> predicate)
        {
            return await _dbSet.Include(p => p.Commande).Where(predicate).ToListAsync();
        }

        public async Task AddAsync(Paiement paiement)
        {
            await _dbSet.AddAsync(paiement);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Paiement paiement)
        {
            _dbSet.Attach(paiement);
            _context.Entry(paiement).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var paiement = await GetByIdAsync(id);
            if (paiement != null)
            {
                _dbSet.Remove(paiement);
                await _context.SaveChangesAsync();
            }
        }
    }
}
