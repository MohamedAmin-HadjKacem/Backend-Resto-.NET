using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Projet_Notre_Resto.Models;
using Projet_Notre_Resto.Repositories;

namespace Projet_Notre_Resto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandeArticleController : ControllerBase
    {
        private readonly CommandeArticleIRepository<CommandeArticle> _repository;

        public CommandeArticleController(CommandeArticleIRepository<CommandeArticle> repository)
        {
            _repository = repository;
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<CommandeArticle>>> GetCommandeArticles()
        {
            var commandeArticles = await _repository.GetAllAsync();
            return Ok(commandeArticles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CommandeArticle>> GetCommandeArticle(int id)
        {
            var commandeArticle = await _repository.GetByIdAsync(id);
            if (commandeArticle == null)
            {
                return NotFound();
            }
            return Ok(commandeArticle);
        }

        [HttpPost("[action]")]
        public async Task<ActionResult<CommandeArticle>> PostCommandeArticle(CommandeArticle commandeArticle)
        {
            var newCommandeArticle = await _repository.AddAsync(commandeArticle);
            return CreatedAtAction(nameof(GetCommandeArticle), new { id = newCommandeArticle.Id }, newCommandeArticle);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCommandeArticle(int id, CommandeArticle commandeArticle)
        {
            if (id != commandeArticle.Id)
            {
                return BadRequest();
            }

            await _repository.UpdateAsync(commandeArticle);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCommandeArticle(int id)
        {
            var result = await _repository.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}