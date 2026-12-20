using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;
using MyLittleRPG.DTOs;
using System.Net.WebSockets;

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

        //Zone de tests et pratiques
        [HttpGet("defense")]
        public async Task<IActionResult> GetByDefense(
        [FromQuery] int defMin, [FromQuery] int defMax)
        {
            var monstres = await _context.Monster
                .Where(m => m.defBase >= defMin && m.defBase <= defMax)
                .ToListAsync();

            return Ok(monstres);
        }

        [HttpGet("tri-pv")]
        public async Task<IActionResult> GetByPv([FromQuery] int pvMin)
        {
            var monstres = await _context.Monster
                .Where(m => m.pvBase >= pvMin)
                .OrderByDescending(m => m.pvBase)
                .ThenBy(m => m.defBase)
                .ToListAsync();
            return Ok(monstres);
        }

        [HttpGet("pagination-force")]
        public async Task<IActionResult> GetPaginatedByForce(
        [FromQuery] int forceMin = 0,
        [FromQuery] int page = 1,
        [FromQuery] int taillePage = 10)
        {
            if (page < 1 || taillePage < 1)
                return BadRequest("Paramètres de pagination invalides.");

            var monstres = await _context.Monster
                .Where(m => m.forceBase >= forceMin)
                .OrderByDescending(m => m.forceBase)
                .ThenBy(m => m.Id)
                .Skip((page - 1) * taillePage)
                .Take(taillePage)
                .ToListAsync();


            return Ok(monstres);
        }

        [HttpGet("statistiques-combat")]
        public async Task<IActionResult> GetByStats([FromQuery] int forceMin = 0)

        {
            var monstres = await _context.Monster.Select(m => new MonsterCombatDTO
            {
                Id = m.Id,
                Nom = m.nom,
                PointsVie = m.pvBase,
                Force = m.forceBase,
                Defense = m.defBase
            })
            .Where(m => m.Force >= forceMin)
            .OrderByDescending(m => m.Force)
            .ToListAsync();


            return Ok(monstres);
        }

        [HttpGet("combat-pagination")]
        public async Task<IActionResult> GetPaginatedByStats(
        [FromQuery] int defMin = 0,
        [FromQuery] int page = 1,
        [FromQuery] int taillePage = 10)
        {
            if (page < 1 || taillePage < 1)
                return BadRequest("Paramètres de pagination invalides.");
            var query = _context.Monster.Where(m => m.defBase >= defMin);
            int totalResultats = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(
                (double)totalResultats / taillePage
            );

            var monstres = await query
                .OrderByDescending(m => m.defBase)
                .ThenBy(m => m.Id)
                .Skip((page - 1) * taillePage)
                .Take(taillePage)
                .Select(m => new MonsterCombatDTO
                {
                    Id = m.Id,
                    Nom = m.nom,
                    PointsVie = m.pvBase,
                    Force = m.forceBase,
                    Defense = m.defBase,
                })
                .ToListAsync();

            var resultat = new MonsterPaginationDTO
            {
                PageActuelle = page,
                TaillePage = taillePage,
                TotalResultats = totalResultats,
                TotalPages = totalPages,
                Monstres = monstres
            };
            return Ok(resultat);
        }

        [HttpGet("instances")]
        public async Task<IActionResult> GetInstanceMonsters(
        [FromQuery] int niveauMin = 1)
        {
            var instances = await _context.InstanceMonsters.Include(i => i.Monster)
            .Include(i => i.Tuile)
            .Where(i => i.Niveau >= niveauMin)
            .OrderByDescending(i => i.Niveau)
            .ToListAsync();

            return Ok(instances);
        }

        [HttpGet("recherche-avancee")]
        public async Task<IActionResult> GetAvancee(
        [FromQuery] int forceMin=0, 
        [FromQuery] int defenseMin = 0, 
        [FromQuery] int pvMax = 100, 
        [FromQuery] string? type = null)
        {
            var monstres = await _context.Monster
            .Where(m => m.forceBase >= forceMin)
            .Where(m => m.defBase >= defenseMin)
            .Where(m => m.pvBase <= pvMax)
            .Where(m => type == null || m.type1 == type || m.type2 == type)
            .OrderByDescending(m => m.forceBase)
            .ThenBy(m => m.nom)
            .ToListAsync();


            return Ok(monstres);
        }

        [HttpGet("recherche-paginee")]
        public async Task<IActionResult> GetPaginated(
        [FromQuery] int defenseMin = 0,
        [FromQuery] int page = 1,
        [FromQuery] int taillePage = 10)
        {
            if (page < 1 || taillePage < 1 || taillePage >50)
                return BadRequest("Paramètres de pagination invalides.");
            var query = _context.Monster.Where(m => m.defBase >= defenseMin);
            int totalResultats = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(
                (double)totalResultats / taillePage
            );

            var monstres = await query
                .OrderByDescending(m => m.defBase)
                .ThenBy(m => m.Id)
                .Skip((page - 1) * taillePage)
                .Take(taillePage)
                .ToListAsync();

            return Ok(new
            {
                PageActuelle = page,
                TaillePage = taillePage,
                TotalResultats = totalResultats,
                TotalPages = totalPages,
                Monstres = monstres

            });
        }

        [HttpGet("resume")]
        public async Task<IActionResult> GetResume(
        [FromQuery] int pvMin = 0,
        [FromQuery] int forceMin = 0)
        {

            var query = _context.Monster.Where(m => m.pvBase >= pvMin && m.forceBase >= forceMin);
            var monstres = await query
                .Select(m => new MonsterResumeDTO
                {
                    Id=m.Id,
                    TypePrincipal=m.type1,
                    Nom=m.nom,
                    PuissanceTotale=m.pvBase+m.defBase+m.forceBase
                }).OrderByDescending(m=>m.PuissanceTotale)
                .ThenBy(m=>m.Nom)
                .ToListAsync();

            return Ok(monstres);

        }

    }
}