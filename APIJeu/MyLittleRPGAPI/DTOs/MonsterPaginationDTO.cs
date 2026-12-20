namespace MyLittleRPG.DTOs
{
    public class MonsterPaginationDTO
    {
        public int PageActuelle { get; set; }
        public int TaillePage { get; set; }
        public int TotalResultats { get; set; }
        public int TotalPages { get; set; }

        public List<MonsterCombatDTO> Monstres { get; set; } = new();
    }
}