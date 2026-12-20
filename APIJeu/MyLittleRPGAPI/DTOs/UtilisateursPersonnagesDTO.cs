using System.Drawing;

namespace MyLittleRPG.DTOs
{
    public class UtilisateursPersonnagesDTO
    {
        public int UtilisateurId { get; set; }
        public string Pseudo { get; set; } = string.Empty;
        public int IdPersonnage { get; set; }
        public string NomPersonnage { get; set; } = string.Empty;
        public int Niveau { get; set; }
        public int? VilleDomicileX { get; set; }
        public int? VilleDomicileY { get; set; }

    }
}
