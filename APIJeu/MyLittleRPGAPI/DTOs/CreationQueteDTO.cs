using System.ComponentModel.DataAnnotations;

namespace MyLittleRPG.DTOs
{
    public class CreationQueteDTO
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(100, ErrorMessage = "Le nom doit faire moins de 100 caractères")]
        public string Nom { get; set; } = string.Empty;
        [Required(ErrorMessage = "La description est obligatoire")]
        [MaxLength(500, ErrorMessage = "La description doit faire moins de 500 caractères")]
        public string Description { get; set; } = string.Empty;
        [Range(0, 1000, ErrorMessage = "L'experience donnee doit etre en 0 et 100")]
        public int ExperienceRecompense { get; set; }
        [Range(1, 100, ErrorMessage = "Le niveau doit etre en 0 et 1000")]
        public int NiveauMinimum { get; set; }
    }
}
