namespace MyLittleRPG.Services
{
    public static class CalculCombat
    {

        public static int CalculerDegats(int force, int defense)
        {
            double facteurAleatoire = 0.8 + Random.Shared.NextDouble() * 0.45;

            double degats = (force - defense) * facteurAleatoire;

            return Math.Max(1, (int)Math.Round(degats));
        }
    }
}
