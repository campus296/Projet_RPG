using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;

namespace MyLittleRPGAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MonsterController : ControllerBase
    {
        private readonly MyLittleRPGContext _context;

        public MonsterController(MyLittleRPGContext context)
        {
            _context = context;
        }

        // Consultation des caractéristiques d'un monstre existant.
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Identifiant de monstre invalide.");

            var monster = await _context.Monster
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new
                {
                    m.Id,
                    m.nom,
                    m.spriteURL,
                    m.type1,
                    m.type2,
                    m.pvBase,
                    m.forceBase,
                    m.defBase,
                    m.xpBase
                })
                .FirstOrDefaultAsync();

            if (monster == null)
                return NotFound();

            return Ok(monster);
        }
    }
}