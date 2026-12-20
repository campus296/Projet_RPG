using System.ComponentModel.DataAnnotations;

namespace MyLittleRPG.DTOs
{
    public class CompetenceDTO
    {
        [Required(ErrorMessage = "Le nom de la compétence est obligatoire.")]
        [MaxLength(50, ErrorMessage = "Le nom de la compétence ne doit pas dépasser 50 caractères.")]
        public string Nom { get; set; } = string.Empty;
        [Required(ErrorMessage = "La description de la compétence est obligatoire.")]
        [MaxLength(250, ErrorMessage = "La description ne doit pas dépasser 250 caractères.")]
        public string Description { get; set; } = string.Empty;
        [Range(0, 100, ErrorMessage = "Le coût en mana doit être un entier positif et inférieur ou égal à 100.")]
        [Required(ErrorMessage = "Le coût en mana est obligatoire.")]
        public int? CoutMana { get; set; }
    }
}
