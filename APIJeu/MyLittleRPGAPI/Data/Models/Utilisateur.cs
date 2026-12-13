using System.ComponentModel.DataAnnotations;

namespace MyLittleRPG.Data.Models
{
    // Classe représentant un utilisateur dans le jeu
    public class Utilisateur
    {
        [Key]
        public int IdUtilisateur { get; set; }

        [Required]
        [MaxLength(45)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string MotDePasse { get; set; } = string.Empty;
        
        //TODO
        //Le pseudo deviendra required lors de l'ajout de DTO
        [MaxLength(45)]
        public string Pseudo { get; set; } = string.Empty;

        public DateTime DateInscription { get; set; } = DateTime.UtcNow;

        public Personnage? Personnage { get; set; }
    }
}