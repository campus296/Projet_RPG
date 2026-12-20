namespace MyLittleRPG.DTOs
{
    public class ConsultationCompetenceDTO
    {
        public int IdCompetence { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CoutMana { get; set; }

    }
}
