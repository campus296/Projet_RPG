namespace MyLittleRPG.DTOs
{
    public class MonsterResumeDTO
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string TypePrincipal { get; set; } = string.Empty;
        public int PuissanceTotale { get; set; }
    }
}
