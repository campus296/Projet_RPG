namespace MyLittleRPG.DTOs
{
    public class ParticipantQueteDTO
    {
        public int IdPersonnage { get; set; }
        public string NomPersonnage { get; set; } = string.Empty;
        public int Niveau { get; set; }
        public int IdUtilisateur { get; set; }
        public string Pseudo { get; set; } = string.Empty;
    }
}
