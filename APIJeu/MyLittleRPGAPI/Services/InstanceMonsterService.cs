using Microsoft.EntityFrameworkCore;
using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;

namespace MyLittleRPG.Services
{
    public class InstanceMonsterService
    {
        private readonly MyLittleRPGContext _context;
        public InstanceMonsterService(MyLittleRPGContext context)
        {
            _context = context;
        }
        // Limite du nombre d'instances de monstres dans le monde
        private const int NombreMaxMonstres = 300;
        // Seuil de régénération des monstres (en nombre d'instances)
        private const int SeuilRegeneration = 10;

        // Calucler le niveau d'un monstre en fonction de la distance à la ville la plus proche
        private int CalculerNiveau(Tuile tuile, List<Tuile> villes)
        {
            if (villes.Count == 0)
                return 1;

            int distanceMin = villes.Min(ville =>
                Math.Abs(tuile.PositionX - ville.PositionX) +
                Math.Abs(tuile.PositionY - ville.PositionY));

            return Math.Max(1, distanceMin);
        }

        // Créer une instance de monstre à partir d'un monstre et d'une tuile
        private InstanceMonster CreerInstanceMonster(Monster monster, Tuile tuile, List<Tuile> villes)
        {
            int niveau = CalculerNiveau(tuile, villes);

            return new InstanceMonster
            {
                MonsterId = monster.Id,

                PositionX = tuile.PositionX,
                PositionY = tuile.PositionY,

                Niveau = niveau,

                PV = monster.pvBase + niveau,
                PVMax = monster.pvBase + niveau,
                Force = monster.forceBase + niveau,
                Defense = monster.defBase + niveau
            };
        }

        // Générer des instances de monstres pour le monde
        public async Task GenererMonstresAsync()
        {
            int nombreActuel = await _context.InstanceMonsters.CountAsync();

            int nombreAGenerer = NombreMaxMonstres - nombreActuel;

            if (nombreAGenerer < SeuilRegeneration)
                return;

            var monstres = await _context.Monster.ToListAsync();

            if (monstres.Count == 0)
                return;

            var villes = await _context.Tile
                .Where(t => t.TypeTuile == TypeTuile.Ville)
                .ToListAsync();

            var positionsOccupees = await _context.InstanceMonsters
                .Select(m => new { m.PositionX, m.PositionY })
                .ToListAsync();

            var positionsJoueurs = await _context.Personnages
                .Select(p => new { p.PositionX, p.PositionY })
                .ToListAsync();

            var positionsInterdites = positionsOccupees
                .Concat(positionsJoueurs)
                .Select(p => (p.PositionX, p.PositionY))
                .ToHashSet();

            var tuilesDisponibles = await _context.Tile
                .Where(t => t.EstTraversable &&
                            t.TypeTuile != TypeTuile.Ville)
                .ToListAsync();

            var tuilesChoisies = tuilesDisponibles
                .Where(t => !positionsInterdites.Contains(
                    (t.PositionX, t.PositionY)))
                .OrderBy(t => Random.Shared.Next())
                .Take(nombreAGenerer)
                .ToList();

            foreach (var tuile in tuilesChoisies)
            {
                var monster = monstres[Random.Shared.Next(monstres.Count)];

                var instance = CreerInstanceMonster(monster, tuile, villes);

                _context.InstanceMonsters.Add(instance);
            }

            await _context.SaveChangesAsync();
        }
    }
}
