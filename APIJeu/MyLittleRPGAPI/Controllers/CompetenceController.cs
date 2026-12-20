using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Construction;
using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;
using MyLittleRPG.DTOs;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace MyLittleRPG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompetenceController : ControllerBase
    {
        private readonly MyLittleRPGContext _context;

        public CompetenceController(MyLittleRPGContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompetence([FromBody] CompetenceDTO competenceDto)
        {
            var competence = new Competence
            {
                Nom = competenceDto.Nom,
                Description = competenceDto.Description,
                CoutMana = competenceDto.CoutMana!.Value
            };
            _context.Competences.Add(competence);
            await _context.SaveChangesAsync();
            return StatusCode(201, competence);
        }

        [HttpPost("{personnageId}/competences/{competenceId}")]
        public async Task<IActionResult> AjouterCompetence(
            int personnageId, int competenceId)
        {
            var personnage = await _context.Personnages
                .Include(p => p.Competences)
                .FirstOrDefaultAsync(p => p.IdPersonnage == personnageId);

            if (personnage == null)
                return NotFound("Personnage introuvable.");

            var competence = await _context.Competences.FindAsync(competenceId);

            if (competence == null)
                return NotFound("Compétence introuvable.");

            if (personnage.Competences.Any(c => c.IdCompetence == competenceId))
                return Conflict("Le personnage possède déjà cette compétence.");

            personnage.Competences.Add(competence);
            await _context.SaveChangesAsync();
            return StatusCode(204);
        }

        [HttpGet("{personnageId}/competences")]
        public async Task<IActionResult> GetCompetences(int personnageId)
        {
            var personnage = await _context.Personnages
                .Include(p => p.Competences)
                .FirstOrDefaultAsync(p => p.IdPersonnage == personnageId);
            if (personnage == null)
                return NotFound("Personnage introuvable.");
            var competencesDto = personnage.Competences
                .Select(c => new ConsultationCompetenceDTO
                {
                    IdCompetence = c.IdCompetence,
                    Nom = c.Nom,
                    Description = c.Description,
                    CoutMana = c.CoutMana
                })
                .OrderBy(c => c.CoutMana)
                .ToList();
            return Ok(competencesDto);
        }
        /*
        [HttpDelete("{personnageId}/competences/{competenceId}")]
        public async Task<IActionResult> RetirerCompetence(int personnageId, int competenceId)
        {
            var personnage = await _context.Personnages
                .Include(p => p.Competences)
                .FirstOrDefaultAsync(p => p.IdPersonnage == personnageId);
            if (personnage == null)
                return NotFound("Personnage introuvable.");
            var competence = personnage.Competences.FirstOrDefault(c => c.IdCompetence == competenceId);
            if ( competence == null)
            {
                return NotFound("Competence introuvable");
            }

            personnage.Competences.Remove(competence);
            await _context.SaveChangesAsync();
            return NoContent();
        }*/

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompetence(int id, [FromBody] CompetenceDTO competenceDto)
        {
            var competence = await _context.Competences.FindAsync(id);
            if (competence == null)
                return NotFound("Compétence introuvable.");
            competence.Nom = competenceDto.Nom;
            competence.Description = competenceDto.Description;
            competence.CoutMana = competenceDto.CoutMana!.Value;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize]
        [HttpGet("me/competences")]
        public async Task<IActionResult> GetMesCompetences()
        {
            var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
            .Include(p => p.Competences)
            .FirstOrDefaultAsync(p => p.UtilisateurId == id);

            if (personnage == null)
                return NotFound("personnage introuvable");

            var competencesDto = personnage.Competences
            .Select(c => new ConsultationCompetenceDTO
            {
                IdCompetence = c.IdCompetence,
                Nom = c.Nom,
                Description = c.Description,
                CoutMana = c.CoutMana
            })
            .OrderBy(c => c.CoutMana)
            .ToList();
            return Ok(competencesDto);
        }

        [Authorize]
        [HttpDelete("{personnageId}/competences/{competenceId}")]
        public async Task<IActionResult> RetirerCompetence(int personnageId, int competenceId)
        {
            var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
                .Include(p => p.Competences)
                .FirstOrDefaultAsync(p => p.IdPersonnage == personnageId);
            if (personnage == null)
                return NotFound("Personnage introuvable.");
            if (personnage.UtilisateurId != id)
                return Forbid();
            var competence = personnage.Competences.FirstOrDefault(c => c.IdCompetence == competenceId);
            if (competence == null)
            {
                return NotFound("Competence introuvable");
            }

            personnage.Competences.Remove(competence);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}