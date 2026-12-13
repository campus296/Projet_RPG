namespace MyLittleRPG.Data.Models
{
    public class InstanceMonster
    {
        public int Id { get; set; }

        public int MonsterId { get; set; }
        public Monster Monster { get; set; } = null!;

        public int PositionX { get; set; }
        public int PositionY { get; set; }
        public Tuile Tuile { get; set; } = null!;

        public int Niveau { get; set; }

        public int PV { get; set; }
        public int PVMax { get; set; }
        public int Force { get; set; }
        public int Defense { get; set; }

        public bool EstVivant()
        {
            return PV > 0;
        }

        public void RecevoirDegats(int degats)
        {
            PV = Math.Max(0, PV - Math.Max(0, degats));
        }

        public int CalculerExperienceDonnee()
        {
            return Monster.xpBase + Niveau * 10;
        }
    }
}
