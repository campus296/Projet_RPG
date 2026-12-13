namespace MyLittleRPG.DTOs
{
    public class CombatResultDTO
    {
        public string Resultat { get; set; } = string.Empty;

        public int PVPersonnage { get; set; }

        public int PVMonster { get; set; }

        public int ExperienceGagnee { get; set; }

        public int NiveauPersonnage { get; set; }

        public bool NiveauAugmente { get; set; }

        public int PositionX { get; set; }

        public int PositionY { get; set; }
    }
}
