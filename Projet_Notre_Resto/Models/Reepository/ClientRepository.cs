using Microsoft.EntityFrameworkCore;
using Projet_Notre_Resto.Models.Reepository;
using Projet_Notre_Resto.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using MonResto.Data;

namespace Projet_Notre_Resto.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly ProjetContext _context;
        private readonly DbSet<Client> _dbSet;

        public ClientRepository(ProjetContext context)
        {
            _context = context;
            _dbSet = context.Set<Client>();
        }

        public async Task<IEnumerable<Client>> GetAllAsync()
        {
            return await _dbSet.Include(c => c.Commandes).ToListAsync();
        }

        public async Task<Client> GetByIdAsync(int id)
        {
            return await _dbSet.Include(c => c.Commandes).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Client>> FindAsync(Expression<Func<Client, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task AddAsync(Client client)
        {
            await _dbSet.AddAsync(client);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Client client)
        {
            _dbSet.Attach(client);
            _context.Entry(client).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var client = await GetByIdAsync(id);
            if (client != null)
            {
                _dbSet.Remove(client);
                await _context.SaveChangesAsync();
            }
        }
    }
}
