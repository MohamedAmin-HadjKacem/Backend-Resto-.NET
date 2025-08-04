using Microsoft.AspNetCore.Mvc;
using Projet_Notre_Resto.Models;
using Projet_Notre_Resto.Models.Reepository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Projet_Notre_Resto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandeController : ControllerBase
    {
        private readonly ICommandeRepository _repository;

        public CommandeController(ICommandeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("[action]")]
        public async Task<ActionResult<IEnumerable<Commande>>> GetCommandes()
        {
            var commandes = await _repository.GetAllAsync();
            return Ok(commandes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Commande>> GetCommande(int id)
        {
            var commande = await _repository.GetByIdAsync(id);
            if (commande == null)
            {
                return NotFound();
            }
            return Ok(commande);
        }

        [HttpPost("[action]")]
        public async Task<ActionResult<Commande>> AddCommande(Commande commande)
        {
            await _repository.AddAsync(commande);
            return CreatedAtAction(nameof(GetCommande), new { id = commande.Id }, commande);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCommande(int id, Commande commande)
        {
            if (id != commande.Id)
            {
                return BadRequest();
            }

            await _repository.UpdateAsync(commande);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCommande(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
