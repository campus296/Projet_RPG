using Microsoft.EntityFrameworkCore;

namespace MyLittleRPG.Data.Models
{
    // Enum représentant les différents types de tuiles dans le jeu
    public enum TypeTuile
    {
        Herbe,
        Eau,
        Montagne,
        Foret,
        Ville,
        Route
    }


    // Classe représentant une tuile dans le jeu
    [PrimaryKey("PositionX","PositionY")]
    public class Tuile
    {
        public const int MapSizeX = 50;
        public const int MapSizeY = 50;

        public int PositionX { get; set; }
        public int PositionY { get; set; }

        public TypeTuile TypeTuile { get; set; }
        public bool EstTraversable { get; set; }
        public bool Decouvert { get; set; } = false;
        public string imageURL { get; set; }

        public Tuile(int positionX, int positionY, TypeTuile typeTuile, bool estTraversable, string imageURL)
        {
            PositionX = positionX;
            PositionY = positionY;
            TypeTuile = typeTuile;
            this.EstTraversable = estTraversable;
            this.imageURL = imageURL;
        }

        public static Dictionary<TypeTuile, string> typeTuileSpriteURL = 
            new Dictionary<TypeTuile, string> 
            {   {TypeTuile.Herbe,"Forest.png" },
                {TypeTuile.Eau,"River.png" },
                {TypeTuile.Montagne,"Mountain.png" },
                {TypeTuile.Foret,"Forest.png" },
                {TypeTuile.Ville,"Town.png" },
                {TypeTuile.Route,"Road.png" },
            };

    }
}
