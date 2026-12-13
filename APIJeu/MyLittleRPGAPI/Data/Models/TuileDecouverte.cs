namespace MyLittleRPG.Data.Models
{
    public class TuileDecouverte
    {
        public int IdPersonnage { get; set; }

        public int PositionX { get; set; }

        public int PositionY { get; set; }

        public Personnage Personnage { get; set; } = null!;

        public Tuile Tuile { get; set; } = null!;
    }
}