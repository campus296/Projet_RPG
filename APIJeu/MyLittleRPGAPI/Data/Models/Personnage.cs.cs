
using System.ComponentModel.DataAnnotations;

namespace MyLittleRPG.Data.Models
{
    // Classe représentant un personnage dans le jeu
    public class Personnage
    {
        [Key]
        public int IdPersonnage { get; set; }

        [Required]
        [MaxLength(45)]
        public string Nom { get; set; } = string.Empty;

        public int Niveau { get; set; } = 1;
        public int Experience { get; set; } = 0;

        public int PointsVie { get; set; } = 100;
        public int PointsVieMax { get; set; } = 100;

        public int Force { get; set; } = 10;
        public int Defense { get; set; } = 10;

        public int PositionX { get; set; } = 0;
        public int PositionY { get; set; } = 0;

        public int? VilleDomicileX { get; set; }
        public int? VilleDomicileY { get; set; }
        public Tuile? VilleDomicile { get; set; }

        public int UtilisateurId { get; set; }
        public Utilisateur Utilisateur { get; set; } = null!;

        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

        public ICollection<Competence> Competences { get; set; } = new List<Competence>();
        public ICollection<Quete> Quetes { get; set; } = new List<Quete>();

        // Méthode pour vérifier si le personnage est vivant
        public bool EstVivant() {
            {
                return PointsVie > 0;
            }
        }

        // Méthode pour recevoir des dégâts
        public void RecevoirDegats(int degats)
        {
            PointsVie = Math.Max(0, PointsVie - Math.Max(0, degats));
        }

        // Méthode pour restaurer les points de vie du personnage
        public void RestaurerPointsVie()
        {
            PointsVie = PointsVieMax;
        }

        // Retourne le personnage à sa ville de domicile si elle est définie
        public void RetournerVilleDomicile()
        {
            if (VilleDomicileX.HasValue && VilleDomicileY.HasValue)
            {
                PositionX = VilleDomicileX.Value;
                PositionY = VilleDomicileY.Value;
            }
        }

        // Méthode pour calculer l'expérience requise pour le prochain niveau
        public int CalculerExperienceRequise()
        {
            return Niveau * 100;
        }

        // Méthode pour augmenter le niveau du personnage et ses statistiques
        private void AugmenterNiveau()
        {
            Niveau++;
            Force++;
            Defense++;
            PointsVieMax++;

            RestaurerPointsVie();
        }

        // Méthode pour ajouter de l'expérience au personnage et gérer les montées de niveau
        public bool AjouterExperience(int experience)
        {
            if (experience <= 0)
                return false;

            Experience += experience;

            bool niveauAugmente = false;

            while (Experience >= CalculerExperienceRequise())
            {
                Experience -= CalculerExperienceRequise();

                AugmenterNiveau();

                niveauAugmente = true;
            }

            return niveauAugmente;
        }
    }
}