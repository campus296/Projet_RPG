using MyLittleRPG.Data.Models;

namespace MyLittleRPG.DTOs
{
    public class EvenementExpeditionDTO
    {
        public int Numero { get; set; } 
        public TypeEvenementExpedition Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public int ExperienceGagnee { get; set; } 
        public int VariationPV { get; set; }
    }
}
