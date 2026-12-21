using MyLittleRPG.Data.Models;
using MyLittleRPG.DTOs;
using System.Runtime.CompilerServices;

namespace MyLittleRPG.Services
{
    public class ExpeditionService
    {
        private static TypeEvenementExpedition GenererTypeEvenement()
        {
            TypeEvenementExpedition type = Random.Shared.Next(0, 100) switch
                {
                    < 40 => TypeEvenementExpedition.Combat,
                    < 60 => TypeEvenementExpedition.Tresor,
                    < 75 => TypeEvenementExpedition.Repos,
                    < 85 => TypeEvenementExpedition.Piege,
                    _ => TypeEvenementExpedition.Rien,
                };

            return type;
        }

        private static EvenementExpeditionDTO SimulerTresor(int numero)
        {
            int expGagnee = Random.Shared.Next(25, 101);

            return new EvenementExpeditionDTO
            {
                Numero = numero,
                Type = TypeEvenementExpedition.Tresor,
                Description = $"Vous avez triuvé un tresor et gagné {expGagnee} XP",
                ExperienceGagnee = expGagnee,
                VariationPV = 0
            };
        }

        private static EvenementExpeditionDTO SimulerPiege(int numero, int pvActuels)
        {
            int degatsRecus = Random.Shared.Next(10, 31);

            if (pvActuels < degatsRecus)
                degatsRecus = pvActuels;

            return new EvenementExpeditionDTO
            {
                Numero = numero,
                Type = TypeEvenementExpedition.Piege,
                Description = $"Vous avez été piégé ! Vous avez reçu {degatsRecus} degats",
                ExperienceGagnee = 0,
                VariationPV = -degatsRecus
            };
        }

        private static EvenementExpeditionDTO SimulerRepos(int numero, int pvMax, int pvActuels)
        {
            int pvRegeneres = Random.Shared.Next(15, 41);

            int pvManquants = pvMax - pvActuels;

            if (pvRegeneres > pvManquants)
                pvRegeneres = pvManquants;

            return new EvenementExpeditionDTO
            {
                Numero = numero,
                Type = TypeEvenementExpedition.Repos,
                Description = $"Vous n'avez rien trouvé et vous êtes donc reposé. Vous avez regenere {pvRegeneres} PV",
                ExperienceGagnee = 0,
                VariationPV = pvRegeneres
            };
        }

        private static EvenementExpeditionDTO SimulerRien(int numero)
        {

            return new EvenementExpeditionDTO
            {
                Numero = numero,
                Type = TypeEvenementExpedition.Rien,
                Description = $"Vous poursuivez votre expédition sans rencontrer de danger.",
                ExperienceGagnee = 0,
                VariationPV = 0
            };
        }

        private static (int Niveau, int PV, int Force, int Defense, int Experience) GenererMonstre(int niveauPersonnage)
        {
            int niveauMonstre = niveauPersonnage + Random.Shared.Next(-2, 3);
            if (niveauMonstre < 1)
                niveauMonstre = 1;
            int pvMonstre = 20 + niveauMonstre * 10;
            int forceMonstre = 5 + niveauMonstre * 2;
            int defenseMonstre = 2 + niveauMonstre * 2;
            int recompenseExperience = niveauMonstre * 25;

            return (niveauMonstre, pvMonstre, forceMonstre, defenseMonstre, recompenseExperience);
        }

        private static EvenementExpeditionDTO SimulerCombat(int numero, Personnage personnage)
        {
            var monstre=GenererMonstre(personnage.Niveau);
            int PVPersonnage = personnage.PointsVie;
            int PVMonstre = monstre.PV;
            int experienceGagnee;
            int variationPV;
            string description;

            while (PVMonstre>0 && PVPersonnage > 0)
            {
                int degatJoueur=CalculCombat.CalculerDegats(personnage.Force, monstre.Defense);
                PVMonstre=PVMonstre - degatJoueur;
                if (PVMonstre <= 0)
                {
                    PVMonstre = 0;
                    break;

                }
                int degatMonstre = CalculCombat.CalculerDegats(monstre.Force, personnage.Defense);
                PVPersonnage = PVPersonnage - degatMonstre;
                if (PVPersonnage < 0)
                    PVPersonnage = 0;
            }

            variationPV = PVPersonnage - personnage.PointsVie;
            if (PVMonstre == 0)
            {
                experienceGagnee = monstre.Experience;

               description = $"Victoire ! vous avez gagnez {experienceGagnee} et perdus {Math.Abs(variationPV)}";

            }
            else
            {
                experienceGagnee = 0;

                description = $"Défaite ! vous avez gagnez {experienceGagnee} et perdus {Math.Abs(variationPV)}";

            }
            return new EvenementExpeditionDTO
            {
                Numero = numero,
                Type = TypeEvenementExpedition.Combat,
                VariationPV = variationPV,
                ExperienceGagnee = experienceGagnee,
                Description = description
            };

        }

        public static ResultatExpeditionDTO SimulerExpedition(Personnage personnage, int nombreEvenements)
        {
            if (personnage == null)
                throw new ArgumentNullException("Le personnage doit être renseigné");
            if (nombreEvenements <=0)
                throw new ArgumentOutOfRangeException("Le nombre d'évènement doit être supérieur à 0");
            if (nombreEvenements > 10)
                throw new ArgumentOutOfRangeException("Le nombre d'évènement doit être inférieur ou égal à 10");
            if (personnage.PointsVie <= 0)
                throw new InvalidOperationException("Vous êtes mort");
            ResultatExpeditionDTO resultat =
                new ResultatExpeditionDTO
                {
                    IdPersonnage = personnage.IdPersonnage,
                    NomPersonnage = personnage.Nom,
                    PVInitial = personnage.PointsVie,
                    NiveauInitial = personnage.Niveau
                };

            for (int i=1 ; i<=nombreEvenements ; i++)
            {
                if (personnage.PointsVie <= 0)
                    break;
                TypeEvenementExpedition type = GenererTypeEvenement();


                EvenementExpeditionDTO evenement = type switch
                {
                    TypeEvenementExpedition.Combat => SimulerCombat(i, personnage),
                    TypeEvenementExpedition.Piege => SimulerPiege(i, personnage.PointsVie),
                    TypeEvenementExpedition.Repos => SimulerRepos(i, personnage.PointsVieMax, personnage.PointsVie),
                    TypeEvenementExpedition.Rien => SimulerRien(i),
                    TypeEvenementExpedition.Tresor => SimulerTresor(i),
                    _ => throw new ArgumentOutOfRangeException(nameof(type))

                };
                resultat.Evenements.Add(evenement);

                personnage.PointsVie += evenement.VariationPV;
                if (evenement.ExperienceGagnee > 0)
                    personnage.AjouterExperience(evenement.ExperienceGagnee);

            }

            resultat.NombreEvenements = resultat.Evenements.Count;
            resultat.PVFinal = personnage.PointsVie;
            resultat.ExperienceGagnee = resultat.Evenements.Sum(e=>e.ExperienceGagnee);
            resultat.NiveauFinal = personnage.Niveau;
            if (personnage.PointsVie > 0)
                resultat.EstReussie = true;
            else
                resultat.EstReussie = false;

         
            return resultat;
        }
    }
}
