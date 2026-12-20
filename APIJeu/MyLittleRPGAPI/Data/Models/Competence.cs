using System.ComponentModel.DataAnnotations;

namespace MyLittleRPG.Data.Models
{
    public class Competence
    {
        [Key]
        public int IdCompetence { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CoutMana { get; set; }
        public ICollection<Personnage> Personnages { get; set; } = new List<Personnage>();
    }
}
