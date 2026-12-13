using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;
using MyLittleRPG.Services;
using System.Security.Claims;
using MyLittleRPG.DTOs;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly MyLittleRPGContext _context;
    private readonly PasswordHasher<Utilisateur> _passwordHasher = new();
    private readonly ExplorationService _explorationService;
    private readonly VilleService _villeService;

    public AuthController(MyLittleRPGContext context, ExplorationService explorationService, VilleService villeService)
    {
        _context = context;
        _explorationService = explorationService;
        _villeService = villeService;
    }


    // POST api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterDto utilisateur)
    {
        // Validation des champs obligatoires
        if (string.IsNullOrWhiteSpace(utilisateur.Email) ||
            string.IsNullOrWhiteSpace(utilisateur.Pseudo) ||
            string.IsNullOrWhiteSpace(utilisateur.MotDePasse))
        {
            return BadRequest("Tous les champs sont obligatoires.");
        }

        // Vérifier si l'email existe déjà
        bool existe = await _context.Utilisateurs
            .AnyAsync(u => u.Email == utilisateur.Email.Trim());

        if (existe)
        {
            return Conflict("Cet email est déjà utilisé.");
        }

        // Création de l'utilisateur
        var nouveauUtilisateur = new Utilisateur
        {
            Email = utilisateur.Email.Trim(),
            Pseudo = utilisateur.Pseudo.Trim(),
            DateInscription = DateTime.UtcNow
        };

        // Hachage du mot de passe
        nouveauUtilisateur.MotDePasse =
            _passwordHasher.HashPassword(
                nouveauUtilisateur,
                utilisateur.MotDePasse);

        // Obtenir la ville de départ la plus proche de la position (9, 9)
        var villeDepart = await _villeService.ObtenirVilleProcheAsync(9, 9);
        if (villeDepart == null)
        {
            return StatusCode(500, "Aucune ville disponible.");
        }

        // Création automatique du personnage
        var personnage = new Personnage
        {
            Nom = nouveauUtilisateur.Pseudo,
            Niveau = 1,
            Experience = 0,
            PointsVie = 100,
            PointsVieMax = 100,
            Force = 10,
            Defense = 10,

            PositionX = villeDepart.PositionX,
            PositionY = villeDepart.PositionY,

            VilleDomicileX = villeDepart.PositionX,
            VilleDomicileY = villeDepart.PositionY,

            DateCreation = DateTime.UtcNow
        };

        // Associer le personnage à son utilisateur
        nouveauUtilisateur.Personnage = personnage;

        // Enregistrer l'utilisateur et son personnage
        _context.Utilisateurs.Add(nouveauUtilisateur);
        await _context.SaveChangesAsync();

        // Découvrir automatiquement les 9 cases de départ
        await _explorationService.DecouvrirAutourAsync(personnage);

        // Enregistrer les découvertes
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Compte créé avec succès.",
            Utilisateur = new
            {
                nouveauUtilisateur.IdUtilisateur,
                nouveauUtilisateur.Email,
                nouveauUtilisateur.Pseudo
            },
            Personnage = new
            {
                personnage.IdPersonnage,
                personnage.Nom,
                personnage.Niveau,
                personnage.PositionX,
                personnage.PositionY
            }
        });
    }

        // POST api/auth/login
        [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginDto utilisateur)
    {
        if (string.IsNullOrWhiteSpace(utilisateur.Email) ||
            string.IsNullOrWhiteSpace(utilisateur.MotDePasse))
        {
            return BadRequest("Email et mot de passe obligatoires.");
        }

        // Rechercher l'utilisateur dans la base
        var utilisateurBD = await _context.Utilisateurs
            .FirstOrDefaultAsync(u => u.Email == utilisateur.Email.Trim());

        if (utilisateurBD == null)
            return Unauthorized("Email ou mot de passe incorrect.");

        // Vérifier le mot de passe
        var resultat = _passwordHasher.VerifyHashedPassword(
            utilisateurBD,
            utilisateurBD.MotDePasse,
            utilisateur.MotDePasse);

        if (resultat == PasswordVerificationResult.Failed)
            return Unauthorized("Email ou mot de passe incorrect.");

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                utilisateurBD.IdUtilisateur.ToString()),

            new Claim(ClaimTypes.Name, utilisateurBD.Pseudo!)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        return Ok(new
        {
            Message = "Connexion réussie.",
            utilisateurBD.IdUtilisateur,
            utilisateurBD.Email,
            utilisateurBD.Pseudo
        });
    }

    // POST api/auth/logout
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Ok("Déconnexion réussie.");
    }

    //
    // GET api/auth/me
    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            IdUtilisateur = User.FindFirstValue(
                ClaimTypes.NameIdentifier),

            Pseudo = User.Identity?.Name
        });
    }
}
