using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;
using MyLittleRPG.DTOs;
using MyLittleRPG.Services;
using System.Security.Claims;

namespace MyLittleRPG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PersonnageController : ControllerBase
    {
        private readonly MyLittleRPGContext _context;
        private readonly ExplorationService _explorationService;
        private readonly GenererTuilesService _genererTuilesService;
        private readonly CombatService _combatService;
        private readonly InstanceMonsterService _instanceMonsterService;

        public PersonnageController(MyLittleRPGContext context, ExplorationService explorationService, GenererTuilesService genererTuilesService, CombatService combatService, InstanceMonsterService instanceMonsterService)
        {
            _context = context;
            _explorationService = explorationService;
            _genererTuilesService = genererTuilesService;
            _combatService = combatService;
            _instanceMonsterService = instanceMonsterService;
        }

        // GET api/Personnage/me
        [HttpGet("me")]
        public async Task<IActionResult> GetMonPersonnage()
        {
            var idUtilisateur = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
                .Where(p => p.UtilisateurId == id)
                .Select(p => new PersonnageDto
                {
                    IdPersonnage = p.IdPersonnage,
                    Nom = p.Nom,
                    Niveau = p.Niveau,
                    Experience = p.Experience,
                    PointsVie = p.PointsVie,
                    PointsVieMax = p.PointsVieMax,
                    Force = p.Force,
                    Defense = p.Defense,
                    PositionX = p.PositionX,
                    PositionY = p.PositionY,
                    DateCreation = p.DateCreation
                })
                .FirstOrDefaultAsync();

            if (personnage == null)
                return NotFound("Aucun personnage associé à ce compte.");

            return Ok(personnage);
        }
        [Authorize]
        [HttpPut("deplacer")]
        public async Task<IActionResult> Deplacer(int x, int y)
        {
            if (x < 0 || y < 0 ||
                x >= Tuile.MapSizeX || y >= Tuile.MapSizeY)
                return BadRequest("Destination hors des limites du monde.");

            var idUtilisateur = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
                .FirstOrDefaultAsync(p => p.UtilisateurId == id);

            if (personnage == null)
                return NotFound("Personnage introuvable.");

            // Vérifier la distance
            int distance = Math.Abs(personnage.PositionX - x)
                         + Math.Abs(personnage.PositionY - y);

            if (distance != 1)
                return BadRequest("Déplacement invalide : une case adjacente seulement.");

            // Récupérer la tuile
            var tuile = await _genererTuilesService
                .ObtenirOuCreerTuileAsync(x, y);

            if (tuile == null)
                return BadRequest("Destination hors des limites du monde.");

            if (!tuile.EstTraversable)
                return BadRequest("Cette tuile n'est pas traversable.");

            // Vérifier la présence d'un monstre
            var monstre = await _context.InstanceMonsters
                .Include(m => m.Monster)
                .FirstOrDefaultAsync(m =>
                    m.PositionX == x &&
                    m.PositionY == y &&
                    m.PV > 0);

            // Déclencher le combat
            if (monstre != null)
            {
                CombatResultDTO resultat =
                    _combatService.ResoudreCombat(personnage, monstre);

                await _explorationService.DecouvrirAutourAsync(personnage);

                await _context.SaveChangesAsync();

                if (resultat.Resultat == "Victoire")
                {
                    await _instanceMonsterService.GenererMonstresAsync();
                }

                return Ok(resultat);
            }

            // Déplacement normal
            personnage.PositionX = x;
            personnage.PositionY = y;

            // Actualiser la ville de domicile
            if (tuile.TypeTuile == TypeTuile.Ville)
            {
                personnage.VilleDomicileX = x;
                personnage.VilleDomicileY = y;
            }

            await _explorationService.DecouvrirAutourAsync(personnage);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Déplacement effectué.",
                PositionX = personnage.PositionX,
                PositionY = personnage.PositionY
            });
        }

        // GET api/Personnage/vision
        [Authorize]
        [HttpGet("vision")]
        public async Task<IActionResult> VoirAutour()
        {
            var idUtilisateur = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
                .AsNoTracking()
                .Where(p => p.UtilisateurId == id)
                .Select(p => new
                {
                    p.IdPersonnage,
                    p.PositionX,
                    p.PositionY
                })
                .FirstOrDefaultAsync();

            if (personnage == null)
                return NotFound("Personnage introuvable.");

            const int rayonVision = 2;

            int minX = personnage.PositionX - rayonVision;
            int maxX = personnage.PositionX + rayonVision;
            int minY = personnage.PositionY - rayonVision;
            int maxY = personnage.PositionY + rayonVision;

            // Récupération des tuiles dans la zone de vision
            var tuiles = await _context.Tile
                .AsNoTracking()
                .Where(t => t.PositionX >= minX &&
                            t.PositionX <= maxX &&
                            t.PositionY >= minY &&
                            t.PositionY <= maxY)
                .Select(t => new
                {
                    t.PositionX,
                    t.PositionY,
                    t.TypeTuile,
                    t.EstTraversable
                })
                .ToListAsync();

            // Récupération des tuiles découvertes
            var decouvertes = await _context.TuilesDecouvertes
                .AsNoTracking()
                .Where(td => td.IdPersonnage == personnage.IdPersonnage &&
                             td.PositionX >= minX &&
                             td.PositionX <= maxX &&
                             td.PositionY >= minY &&
                             td.PositionY <= maxY)
                .Select(td => new
                {
                    td.PositionX,
                    td.PositionY
                })
                .ToListAsync();

            var positionsDecouvertes = decouvertes
                .Select(d => (d.PositionX, d.PositionY))
                .ToHashSet();

            // Récupération et conversion des monstres en DTO
            var monstres = await _context.InstanceMonsters
                .AsNoTracking()
                .Where(m => m.PositionX >= minX &&
                            m.PositionX <= maxX &&
                            m.PositionY >= minY &&
                            m.PositionY <= maxY &&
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
                .ToListAsync();

            // Association des monstres à leurs coordonnées
            var monstresParPosition = monstres.ToDictionary(
                m => (m.PositionX, m.PositionY));

            // Construction des DTO des tuiles
            var resultat = tuiles.Select(t =>
            {
                bool decouvert = positionsDecouvertes.Contains(
                    (t.PositionX, t.PositionY));

                monstresParPosition.TryGetValue(
                    (t.PositionX, t.PositionY),
                    out var monstre);

                return new TuileDto
                {
                    PositionX = t.PositionX,
                    PositionY = t.PositionY,
                    TypeTuile = t.TypeTuile,
                    EstTraversable = t.EstTraversable,
                    Decouvert = decouvert,
                    Monstre = decouvert ? monstre : null
                };

            }).ToList();

            return Ok(new GameGridDTO
            {
                PositionX = personnage.PositionX,
                PositionY = personnage.PositionY,
                Tuiles = resultat
            });
        }


        // POST api/Personnage/explorer
        [HttpPost("explorer")]
        public async Task<IActionResult> Explorer(int x, int y)
        {
            // Vérifier que les coordonnées sont valides
            if (x < 0 || y < 0 || x >= Tuile.MapSizeX || y >= Tuile.MapSizeY)
                return BadRequest("Coordonnées hors des limites du monde.");

            var idUtilisateur = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();

            var personnage = await _context.Personnages
                .FirstOrDefaultAsync(p => p.UtilisateurId == id);

            if (personnage == null)
                return NotFound("Personnage introuvable.");

            // Vérifier que la case se trouve dans la vision 5x5
            int distanceX = Math.Abs(personnage.PositionX - x);
            int distanceY = Math.Abs(personnage.PositionY - y);

            if (distanceX > 2 || distanceY > 2)
                return BadRequest("Cette tuile est hors de votre vision.");

            bool nouvelleDecouverte = await _explorationService
                .DecouvrirTuileAsync(personnage, x, y);

            // Enregistrer la tuile générée et sa découverte
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = nouvelleDecouverte
                    ? "Tuile découverte."
                    : "Tuile déjà découverte ou hors du monde.",
                PositionX = x,
                PositionY = y,
                NouvelleDecouverte = nouvelleDecouverte
            });
        }

        //Zone de tests et pratiques
        [HttpGet("utilisateurs-personnages")]
        public async Task<IActionResult> GetUtilisateursPersonnages(
        [FromQuery] int niveauMin = 1)
        {
    
            var users=await _context.Utilisateurs.Include(u => u.Personnage)
            .ThenInclude(p => p.VilleDomicile)
            .Where(u => u.Personnage != null && u.Personnage.Niveau >= niveauMin)
            .OrderByDescending(u => u.Personnage.Niveau)
            .ToListAsync();

            var resultat = users.Select(u => new UtilisateursPersonnagesDTO
            {
                UtilisateurId = u.IdUtilisateur,
                Pseudo = u.Pseudo,
                IdPersonnage = u.Personnage!.IdPersonnage,
                NomPersonnage = u.Personnage.Nom,
                Niveau = u.Personnage.Niveau,
                VilleDomicileX = u.Personnage.VilleDomicile?.PositionX,
                VilleDomicileY = u.Personnage.VilleDomicile?.PositionY
            }).ToList();

            return Ok(resultat);
        }
    }
}