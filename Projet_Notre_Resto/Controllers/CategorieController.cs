using Microsoft.AspNetCore.Mvc;
using Projet_Notre_Resto.Models;
using Projet_Notre_Resto.Models.Reepository;
using Projet_Notre_Resto.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Projet_Notre_Resto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorieController : ControllerBase
    {
        private readonly ICategorieRepository _repository;

        public CategorieController(ICategorieRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<Categorie>>> GetCategories()
        {
            var categories = await _repository.GetAllAsync();
            return Ok(categories);
        }

        // Nouveau Endpoint : Récupérer les articles par catégorie
        [HttpGet("GetArticlesByCategory/{categoryId}")]
        public async Task<ActionResult<IEnumerable<Article>>> GetArticlesByCategory(int categoryId)
        {
            var articles = await _repository.GetAllAsync();

            // Filtrer les articles par catégorie
            var filteredArticles = articles.Where(article => article.Id == categoryId).ToList();

            if (filteredArticles == null || filteredArticles.Count == 0)
            {
                return NotFound("Aucun article trouvé pour cette catégorie.");
            }

            return Ok(filteredArticles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Categorie>> GetCategorie(int id)
        {
            var categorie = await _repository.GetByIdAsync(id);
            if (categorie == null)
            {
                return NotFound();
            }
            return Ok(categorie);
        }

        [HttpPost]
        public async Task<ActionResult<Categorie>> AddCategorie(Categorie categorie)
        {
            await _repository.AddAsync(categorie);
            return CreatedAtAction(nameof(GetCategorie), new { id = categorie.Id }, categorie);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategorie(int id, Categorie categorie)
        {
            if (id != categorie.Id)
            {
                return BadRequest();
            }

            await _repository.UpdateAsync(categorie);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategorie(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
