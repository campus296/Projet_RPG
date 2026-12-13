namespace MyLittleRPG.DTOs
{
    public class GameGridDTO
    {
        public int PositionX { get; set; }
        public int PositionY { get; set; }

        public List<TuileDto> Tuiles { get; set; } = new();

        public int NombreTuiles => Tuiles.Count;
    }
}
