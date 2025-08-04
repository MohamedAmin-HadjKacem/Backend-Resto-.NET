using Microsoft.EntityFrameworkCore;
using MonResto.Data;
using Projet_Notre_Resto.Models;
using Projet_Notre_Resto.Models.Reepository;
using System.Linq.Expressions;

namespace Projet_Notre_Resto.Repositories
{
    public class ArticleRepository : IArticleRepository
    {
        private readonly ProjetContext _context;
        private readonly DbSet<Article> _dbSet;

        public ArticleRepository(ProjetContext context)
        {
            _context = context;
            _dbSet = context.Set<Article>();
        }

        public async Task<IEnumerable<Article>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<Article> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<Article>> FindAsync(Expression<Func<Article, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task AddAsync(Article article)
        {
            await _dbSet.AddAsync(article);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Article article)
        {
            _dbSet.Attach(article);
            _context.Entry(article).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var article = await GetByIdAsync(id);
            if (article != null)
            {
                _dbSet.Remove(article);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Article>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Articles
                .Where(x => x.CategorieId == categoryId)
                .ToListAsync();
        }
    }
}
