namespace MyLittleRPG.DTOs
{
    public class ResultatExpeditionDTO
    {
        public int IdPersonnage { get; set; }
        public int NombreEvenements { get; set; }
        public int PVInitial { get; set; }
        public int PVFinal { get; set; }
        public int ExperienceGagnee { get; set; }
        public int NiveauInitial { get; set; }
        public int NiveauFinal { get; set; }
        public bool EstReussie { get; set; }
        public List<EvenementExpeditionDTO> Evenements { get; set; } = new List<EvenementExpeditionDTO>();
        public string NomPersonnage { get; set; } = string.Empty;
    }
}
