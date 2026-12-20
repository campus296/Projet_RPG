using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Construction;
using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;
using MyLittleRPG.DTOs;
using System.Security.Claims;

namespace MyLittleRPG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QueteController : ControllerBase
    {
        private readonly MyLittleRPGContext _context;

        public QueteController(MyLittleRPGContext context)
        {
            _context = context;
        }


        [HttpPost]
        public async Task<IActionResult> CreateQuete([FromBody] CreationQueteDTO queteDTO)
        {
            var quete = new Quete
            {
                Nom = queteDTO.Nom,
                Description = queteDTO.Description,
                ExperienceRecompense = queteDTO.ExperienceRecompense,
                NiveauMinimum = queteDTO.NiveauMinimum

            };
            bool existeDeja = await _context.Quetes
            .AnyAsync(q => q.Nom == queteDTO.Nom);
            if (existeDeja)
            {
                return Conflict("Ce nom est déjà utilisé.");
            }
            _context.Quetes.Add(quete);
            await _context.SaveChangesAsync();
            return StatusCode(201, quete);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuete(int id, [FromBody] CreationQueteDTO queteDTO)
        {
            var quete = await _context.Quetes.FindAsync(id);
            if (quete == null)
                return NotFound("Quete introuvable.");
            quete.Nom = queteDTO.Nom;
            quete.Description = queteDTO.Description;
            quete.ExperienceRecompense = queteDTO.ExperienceRecompense;
            quete.NiveauMinimum = queteDTO.NiveauMinimum;

            bool existeDeja = await _context.Quetes
            .AnyAsync(q => q.Nom == queteDTO.Nom && q.IdQuete != id);
            if (existeDeja)
            {
                return Conflict("Ce nom est déjà utilisé.");
            }
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize]
        [HttpPost("{queteId}/personnages/{personnageId}")]
        public async Task<IActionResult> AjouterQuete(
            int personnageId, int queteId)
        {
            var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
                .Include(p => p.Quetes)
                .FirstOrDefaultAsync(p => p.IdPersonnage == personnageId);

            if (personnage == null)
                return NotFound("Personnage introuvable.");

            if (personnage.UtilisateurId != id)
                return Forbid();

            var quete = await _context.Quetes.FindAsync(queteId);

            if (quete == null)
                return NotFound("Quete introuvable.");

            if (personnage.Quetes.Any(c => c.IdQuete == queteId))
                return Conflict("Le personnage possède déjà cette quete.");

            if (personnage.Niveau < quete.NiveauMinimum)
                return BadRequest("Le niveau du personnage est trop bas pour cette quete");

            personnage.Quetes.Add(quete);
            await _context.SaveChangesAsync();
            return StatusCode(204);
        }

        [Authorize]
        [HttpDelete("{queteId}/quetes/{personnageId}")]
        public async Task<IActionResult> RetirerQuete(int personnageId, int queteId)
        {
            var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
                .Include(p => p.Quetes)
                .FirstOrDefaultAsync(p => p.IdPersonnage == personnageId);
            if (personnage == null)
                return NotFound("Personnage introuvable.");
            if (personnage.UtilisateurId != id)
                return Forbid();
            var quete = personnage.Quetes.FirstOrDefault(c => c.IdQuete == queteId);
            if (quete == null)
            {
                return NotFound("Quete introuvable");
            }

            personnage.Quetes.Remove(quete);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [Authorize]
        [HttpGet("{queteId}/personnages")]
        public async Task<IActionResult> GetQuetes(int queteId)
        {
            var quete = await _context.Quetes
                .Include(q => q.Personnages)
                .FirstOrDefaultAsync(q => q.IdQuete == queteId);
            if (quete == null)
                return NotFound("Quete introuvable.");
            var personnageQueteDTO = quete.Personnages
                .Select(p => new PersonnageQueteDTO
                {
                    IdPersonnage = p.IdPersonnage,
                    Nom = p.Nom,
                    Niveau = p.Niveau,
                    Experience = p.Experience
                })
                .OrderByDescending(p => p.Niveau)
                .ThenBy(p => p.Nom)
                .ToList();

            return Ok(personnageQueteDTO);
        }

        [HttpGet("{queteId}/participants")]
        public async Task<IActionResult> GetParticipants(int queteId)
        {
            var quete = await _context.Quetes
            .Include(q => q.Personnages)
            .ThenInclude(p=>p.Utilisateur)
            .FirstOrDefaultAsync(q => q.IdQuete == queteId);
            if (quete == null)
                return NotFound("Quete introuvable.");

            var participantQueteDto = quete.Personnages
                .Select(p => new ParticipantQueteDTO
                {
                    IdPersonnage = p.IdPersonnage,
                    NomPersonnage = p.Nom,
                    Niveau=p.Niveau,
                    IdUtilisateur = p.Utilisateur.IdUtilisateur,
                    Pseudo = p.Utilisateur.Pseudo
                })
                .OrderByDescending(p => p.Niveau)
                .ThenBy(p => p.Pseudo)
                .ToList();

            return Ok(participantQueteDto);
        }

        [Authorize]
        [HttpGet("me/quetes")]
        public async Task<IActionResult> GetMesQuetes()
        {
            var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
            .Include(p => p.Quetes)
            .FirstOrDefaultAsync(p => p.UtilisateurId == id);

            if (personnage == null)
                return NotFound("personnage introuvable");

            var consultationQueteDTO = personnage.Quetes
            .Select(q => new ConsultationQueteDTO
            {
                IdQuete = q.IdQuete,
                Nom=q.Nom,
                Description=q.Description,
                ExperienceRecompense=q.ExperienceRecompense,
                NiveauMinimum=q.NiveauMinimum
            })
            .OrderByDescending(q=>q.ExperienceRecompense)
            .ToList();
            return Ok(consultationQueteDTO);
        }
    }
}
