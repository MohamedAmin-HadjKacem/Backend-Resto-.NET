using Microsoft.AspNetCore.Mvc;
using Projet_Notre_Resto.Models;
using Projet_Notre_Resto.Models.Reepository;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Projet_Notre_Resto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaiementController : ControllerBase
    {
        private readonly IPaiementRepository _repository;

        public PaiementController(IPaiementRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiements()
        {
            var paiements = await _repository.GetAllAsync();
            return Ok(paiements);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Paiement>> GetPaiement(int id)
        {
            var paiement = await _repository.GetByIdAsync(id);
            if (paiement == null)
            {
                return NotFound();
            }
            return Ok(paiement);
        }

        [HttpPost]
        public async Task<ActionResult<Paiement>> AddPaiement(Paiement paiement)
        {
            await _repository.AddAsync(paiement);
            return CreatedAtAction(nameof(GetPaiement), new { id = paiement.Id }, paiement);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePaiement(int id, Paiement paiement)
        {
            if (id != paiement.Id)
            {
                return BadRequest();
            }

            await _repository.UpdateAsync(paiement);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaiement(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
