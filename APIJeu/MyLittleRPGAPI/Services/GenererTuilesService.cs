using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MyLittleRPG.Services
{
    public class GenererTuilesService
    {
        private readonly MyLittleRPGContext _context;

        public GenererTuilesService(MyLittleRPGContext context)
        {
            _context = context;
        }

        public async Task<Tuile?> ObtenirOuCreerTuileAsync(int x, int y)
        {
            // Vérifier les limites du monde
            if (x < 0 || y < 0 ||
                x >= Tuile.MapSizeX || y >= Tuile.MapSizeY)
            {
                return null;
            }

            // Chercher la tuile existante, y compris dans le suivi EF
            var tuile = await _context.Tile.FindAsync(x, y);

            if (tuile != null)
                return tuile;

            // Générer une nouvelle tuile
            (TypeTuile type, bool traversable) =
                Random.Shared.Next(0, 100) switch
                {
                    < 20 => (TypeTuile.Herbe, true),
                    < 30 => (TypeTuile.Eau, false),
                    < 45 => (TypeTuile.Montagne, false),
                    < 60 => (TypeTuile.Foret, true),
                    < 61 => (TypeTuile.Ville, true),
                    _ => (TypeTuile.Route, true)
                };

            tuile = new Tuile(
                x,
                y,
                type,
                traversable,
                Tuile.typeTuileSpriteURL[type]
            );

            _context.Tile.Add(tuile);

            // Le contrôleur ou service appelant enregistre les changements.
            return tuile;
        }

        // Générer toutes les tuiles du monde
        public async Task GenererCarteCompleteAsync()
        {
            var tuilesExistantes = await _context.Tile
                .Select(t => new { t.PositionX, t.PositionY })
                .ToListAsync();

            var positionsExistantes = tuilesExistantes
                .Select(t => (t.PositionX, t.PositionY))
                .ToHashSet();

            for (int x = 0; x < Tuile.MapSizeX; x++)
            {
                for (int y = 0; y < Tuile.MapSizeY; y++)
                {
                    if (!positionsExistantes.Contains((x, y)))
                    {
                        await ObtenirOuCreerTuileAsync(x, y);
                    }
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}