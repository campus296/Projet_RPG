using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;

namespace MyLittleRPG.Services
{
    public class ExplorationService
    {
        private readonly MyLittleRPGContext _context;
        private readonly GenererTuilesService _genererTuilesService;

        public ExplorationService(
            MyLittleRPGContext context,
            GenererTuilesService genererTuilesService)
        {
            _context = context;
            _genererTuilesService = genererTuilesService;
        }

        public async Task<bool> DecouvrirTuileAsync(Personnage personnage, int x, int y)
        {
            if (x < 0 || y < 0 || x >= Tuile.MapSizeX || y >= Tuile.MapSizeY)
                return false;

            bool dejaDecouverte = _context.TuilesDecouvertes.Local.Any(td =>
                td.IdPersonnage == personnage.IdPersonnage &&
                td.PositionX == x && td.PositionY == y);

            if (dejaDecouverte || await _context.TuilesDecouvertes.AnyAsync(td =>
                td.IdPersonnage == personnage.IdPersonnage &&
                td.PositionX == x && td.PositionY == y))
                return false;

            var tuile = await _genererTuilesService.ObtenirOuCreerTuileAsync(x, y);
            if (tuile == null)
                return false;

            _context.TuilesDecouvertes.Add(new TuileDecouverte
            {
                IdPersonnage = personnage.IdPersonnage,
                PositionX = x,
                PositionY = y
            });
            return true;
        }

        public async Task DecouvrirAutourAsync(Personnage personnage)
        {
            int minX = Math.Max(0, personnage.PositionX - 1);
            int maxX = Math.Min(Tuile.MapSizeX - 1, personnage.PositionX + 1);
            int minY = Math.Max(0, personnage.PositionY - 1);
            int maxY = Math.Min(Tuile.MapSizeY - 1, personnage.PositionY + 1);

            var decouvertes = await _context.TuilesDecouvertes
                .Where(td => td.IdPersonnage == personnage.IdPersonnage &&
                             td.PositionX >= minX && td.PositionX <= maxX &&
                             td.PositionY >= minY && td.PositionY <= maxY)
                .Select(td => new { td.PositionX, td.PositionY })
                .ToListAsync();

            var positionsConnues = decouvertes
                .Select(td => (td.PositionX, td.PositionY))
                .ToHashSet();

            foreach (var td in _context.TuilesDecouvertes.Local
                .Where(td => td.IdPersonnage == personnage.IdPersonnage))
            {
                positionsConnues.Add((td.PositionX, td.PositionY));
            }

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (positionsConnues.Contains((x, y)))
                        continue;

                    var tuile = await _genererTuilesService.ObtenirOuCreerTuileAsync(x, y);
                    if (tuile == null)
                        continue;

                    _context.TuilesDecouvertes.Add(new TuileDecouverte
                    {
                        IdPersonnage = personnage.IdPersonnage,
                        PositionX = x,
                        PositionY = y
                    });
                    positionsConnues.Add((x, y));
                }
            }
        }
    }
}