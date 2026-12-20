using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;
using MyLittleRPG.DTOs;
using System.Security.Claims;

namespace MyLittleRPG.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TuileController : ControllerBase
    {
        private readonly MyLittleRPGContext _context;

        public TuileController(MyLittleRPGContext context)
        {
            _context = context;
        }

        // Consultation des caractéristiques d'une tuile existante.
        // GET api/Tuile/{x}/{y} 
        [HttpGet("{x}/{y}")]
        public async Task<ActionResult<TuileDto>> GetTuile(int x, int y)
        {
            if (x < 0 || y < 0 ||
                x >= Tuile.MapSizeX || y >= Tuile.MapSizeY)
                return BadRequest("Coordonnées invalides.");

            var idUtilisateur = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
                .AsNoTracking()
                .Where(p => p.UtilisateurId == id)
                .Select(p => new
                {
                    p.IdPersonnage
                })
                .FirstOrDefaultAsync();

            if (personnage == null)
                return NotFound("Personnage introuvable.");

            var tuile = await _context.Tile
                .AsNoTracking()
                .Where(t => t.PositionX == x && t.PositionY == y)
                .Select(t => new TuileDto
                {
                    PositionX = t.PositionX,
                    PositionY = t.PositionY,
                    TypeTuile = t.TypeTuile,
                    EstTraversable = t.EstTraversable
                })
                .FirstOrDefaultAsync();

            if (tuile == null)
                return NotFound("Tuile introuvable.");

            tuile.Decouvert = await _context.TuilesDecouvertes
                .AnyAsync(td =>
                    td.IdPersonnage == personnage.IdPersonnage &&
                    td.PositionX == x &&
                    td.PositionY == y);

            if (tuile.Decouvert)
            {
                tuile.Monstre = await _context.InstanceMonsters
                    .AsNoTracking()
                    .Where(m =>
                        m.PositionX == x &&
                        m.PositionY == y &&
                        m.PV > 0)
                    .Select(m => new InstanceMonsterDTO
                    {
                        Id = m.Id,
                        MonsterId = m.MonsterId,
                        Nom = m.Monster.nom,
                        SpriteUrl = m.Monster.spriteURL,
                        Niveau = m.Niveau,
                        PositionX = m.PositionX,
                        PositionY = m.PositionY,
                        PV = m.PV,
                        PVMax = m.PVMax,
                        Force = m.Force,
                        Defense = m.Defense,
                        ExperienceDonnee = m.Monster.xpBase + m.Niveau * 10,
                        EstVivant = m.PV > 0
                    })
                    .FirstOrDefaultAsync();
            }

            return Ok(tuile);
        }
    }
}