using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Projet_Notre_Resto.Models;
using MonResto.Data;

namespace Projet_Notre_Resto.Repositories
{
    public class CommandeArticleRepository : CommandeArticleIRepository<CommandeArticle>
    {
        private readonly ProjetContext _context;

        public CommandeArticleRepository(ProjetContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CommandeArticle>> GetAllAsync()
        {
            return await _context.CommandeArticle
                .Include(ca => ca.Article) // Inclure la propriété de navigation Article
                .Include(ca => ca.Commande) // Inclure la propriété de navigation Commande
                .ToListAsync();
        }

        public async Task<CommandeArticle> GetByIdAsync(int id)
        {
            return await _context.CommandeArticle
                .Include(ca => ca.Article) 
                .Include(ca => ca.Commande) 
                .FirstOrDefaultAsync(ca => ca.Id == id);
        }

        public async Task<CommandeArticle> AddAsync(CommandeArticle entity)
        {
            _context.CommandeArticle.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<CommandeArticle> UpdateAsync(CommandeArticle entity)
        {
            _context.CommandeArticle.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.CommandeArticle.FindAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.CommandeArticle.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}