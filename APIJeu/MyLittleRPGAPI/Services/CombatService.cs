using MyLittleRPG.Data.Context;
using MyLittleRPG.Data.Models;
using MyLittleRPG.DTOs;

namespace MyLittleRPG.Services
{
    public class CombatService
    {

        private readonly MyLittleRPGContext _context;

        public CombatService(MyLittleRPGContext context)
        {
            _context = context;
        }

        private int CalculerDegats(int force, int defense)
        {
            double facteurAleatoire = 0.8 + Random.Shared.NextDouble() * 0.45;

            double degats = (force - defense) * facteurAleatoire;

            return Math.Max(1, (int)Math.Round(degats));
        }

        public CombatResultDTO ResoudreCombat(Personnage personnage, InstanceMonster monstre)
        {
            int degatsMonstre = CalculerDegats(
                personnage.Force, monstre.Defense);

            int degatsPersonnage = CalculerDegats(
                monstre.Force, personnage.Defense);

            monstre.RecevoirDegats(degatsMonstre);
            personnage.RecevoirDegats(degatsPersonnage);

            string resultat;
            int experienceGagnee = 0;
            bool niveauAugmente = false;

            if (!monstre.EstVivant())
            {
                resultat = "Victoire";

                experienceGagnee = monstre.CalculerExperienceDonnee();

                niveauAugmente = personnage.AjouterExperience(
                    experienceGagnee);

                personnage.PositionX = monstre.PositionX;
                personnage.PositionY = monstre.PositionY;

                if (!personnage.EstVivant())
                    personnage.RestaurerPointsVie();

                _context.InstanceMonsters.Remove(monstre);
            }
            else if (!personnage.EstVivant())
            {
                resultat = "Defaite";

                personnage.RetournerVilleDomicile();
                personnage.RestaurerPointsVie();
            }
            else
            {
                resultat = "Indecis";
            }

            return new CombatResultDTO
            {
                Resultat = resultat,
                PVPersonnage = personnage.PointsVie,
                PVMonster = monstre.PV,
                ExperienceGagnee = experienceGagnee,
                NiveauPersonnage = personnage.Niveau,
                NiveauAugmente = niveauAugmente,
                PositionX = personnage.PositionX,
                PositionY = personnage.PositionY
            };
        }
    }
}