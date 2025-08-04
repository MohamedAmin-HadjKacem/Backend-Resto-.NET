using System.Linq.Expressions;

namespace Projet_Notre_Resto.Models.Reepository
{
        public interface IArticleRepository
    {
            Task<IEnumerable<Article>> GetAllAsync();
            Task<Article> GetByIdAsync(int id);
            Task<IEnumerable<Article>> FindAsync(Expression<Func<Article, bool>> predicate);
            Task AddAsync(Article article);
            Task UpdateAsync(Article article);
            Task DeleteAsync(int id);
            Task<IEnumerable<Article>> GetByCategoryIdAsync(int categoryId);
    }
    }
