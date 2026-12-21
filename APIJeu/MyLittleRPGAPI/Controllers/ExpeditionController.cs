using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.DTOs;
using MyLittleRPG.Services;
using System.Security.Claims;

namespace MyLittleRPG.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ExpeditionController : ControllerBase
    {

        private readonly MyLittleRPGContext _context;

        public ExpeditionController(MyLittleRPGContext context)
        {
            _context = context;
        }


        [HttpPost("simuler")]
        public async Task<IActionResult> SimulerExpedition(
        [FromBody] SimulationDTO dto)
        {
            var idUtilisateur = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idUtilisateur, out int id))
                return Unauthorized();
            var personnage = await _context.Personnages.FirstOrDefaultAsync(p => p.UtilisateurId == id);

            if (personnage == null)
                return NotFound("Personnage introuvable");
            if (personnage.PointsVie <= 0)
                return BadRequest("Perosnnage mort");

            var resultat = ExpeditionService.SimulerExpedition(personnage, dto.NombreEvenements);

            if (personnage.EstVivant() == false)
            {
                personnage.RetournerVilleDomicile();
                personnage.RestaurerPointsVie();

            }

            await _context.SaveChangesAsync();
            return Ok(resultat);
        }
    }
}
