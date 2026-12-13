using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;

namespace MyLittleRPG.Services
{
    public class VilleService
    {
        private readonly MyLittleRPGContext _context;

        public VilleService(MyLittleRPGContext context)
        {
            _context = context;
        }

        // Obtenir la ville la plus proche d'une position donnée
        public async Task<Tuile?> ObtenirVilleProcheAsync(int x, int y)
        {
            var villes = await _context.Tile
                .Where(t => t.TypeTuile == TypeTuile.Ville)
                .ToListAsync();

            return villes.MinBy(v =>
                Math.Abs(v.PositionX - x) +
                Math.Abs(v.PositionY - y));
        }

        // Initialiser les villes domiciles pour tous les personnages (évite que d'anciens personnages n'est pas de ville)
        public async Task InitialiserVillesDomicilesAsync()
        {
            var personnages = await _context.Personnages
                .Where(p => p.VilleDomicileX == null ||
                            p.VilleDomicileY == null)
                .ToListAsync();

            foreach (var personnage in personnages)
            {
                var ville = await ObtenirVilleProcheAsync(
                    personnage.PositionX,
                    personnage.PositionY);

                if (ville == null)
                    continue;

                personnage.VilleDomicileX = ville.PositionX;
                personnage.VilleDomicileY = ville.PositionY;
            }

            await _context.SaveChangesAsync();
        }
    }
}