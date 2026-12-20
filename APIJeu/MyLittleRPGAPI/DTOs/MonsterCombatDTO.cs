namespace MyLittleRPG.DTOs
{
    public class MonsterCombatDTO
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public int PointsVie { get; set; }
        public int Force { get; set; }
        public int Defense { get; set; }

    }
}
