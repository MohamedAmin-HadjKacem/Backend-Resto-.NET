using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Projet_Notre_Resto.Models;
using Projet_Notre_Resto.Models.Reepository;

namespace Projet_Notre_Resto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticleController : ControllerBase
    {
        private readonly IArticleRepository articleRepository;

        public ArticleController(IArticleRepository articleRepository)
        {
            this.articleRepository = articleRepository;
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<Article>>> GetArticles()
        {
            var articles = await articleRepository.GetAllAsync();
            return Ok(articles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Article>> GetArticle(int id)
        {
            var article = await articleRepository.GetByIdAsync(id);
            if (article == null)
            {
                return NotFound();
            }
            return Ok(article);
        }

        [HttpPost("[action]")]
        public async Task<ActionResult<Article>> AddArticle(Article article)
        {
            await articleRepository.AddAsync(article);
            return CreatedAtAction(nameof(GetArticle), new { id = article.Id }, article);
        }

        [HttpPut("[action]/{id}")]
        public async Task<IActionResult> UpdateArticle(int id, Article article)
        {
            if (id != article.Id)
            {
                return BadRequest();
            }

            await articleRepository.UpdateAsync(article);
            return NoContent();
        }

        [HttpDelete("[action]/{id}")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            await articleRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("category/{categoryId}")]
        public async Task<ActionResult<IEnumerable<Article>>> GetArticlesByCategoryId(int categoryId)
        {
            var articles = await articleRepository.GetByCategoryIdAsync(categoryId);

            if (articles == null || !articles.Any())
            {
                return NotFound($"No articles found for category ID: {categoryId}");
            }

            return Ok(articles);
        }
    }
}

