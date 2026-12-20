namespace MyLittleRPG.DTOs
{
    public class ConsultationQueteDTO
    {
        public int IdQuete { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ExperienceRecompense { get; set; }
        public int NiveauMinimum { get; set; }
    }
}
