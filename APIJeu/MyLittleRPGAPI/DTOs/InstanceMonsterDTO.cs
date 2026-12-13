namespace MyLittleRPG.DTOs
{
    public class InstanceMonsterDTO
    {
        public int Id { get; set; }
        public int MonsterId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string SpriteUrl { get; set; } = string.Empty;
        public int Niveau { get; set; }

        // Position sur la carte
        public int PositionX { get; set; }
        public int PositionY { get; set; }

        // Statistiques du monstre
        public int PV { get; set; }
        public int PVMax { get; set; }
        public int Force { get; set; }
        public int Defense { get; set; }

        // Informations supplémentaires
        public int ExperienceDonnee { get; set; }
        public bool EstVivant { get; set; }
    }
}
