namespace MyLittleRPG.Data.Models
{
    // Classe représentant un monstre dans le jeu
    public class Monster
    {
        public int Id {  get; set; }
        public int pokemonId { get; set; }
        public string nom {  get; set; }
        public int pvBase { get; set; }
        public int forceBase { get; set; }
        public int defBase { get; set; }
        public int xpBase { get; set; }
        public string spriteURL { get; set; }
        public string type1 { get; set; }
        public string? type2 { get; set; }
        public bool decouvert { get; set; } = false;

        public Monster(int id, int pokemonId, string nom, int pvBase, int forceBase, int defBase, int xpBase, string spriteURL, string type1, string? type2)
        {
            Id = id;
            this.pokemonId = pokemonId;
            this.nom = nom;
            this.pvBase = pvBase;
            this.forceBase = forceBase;
            this.defBase = defBase;
            this.xpBase = xpBase;
            this.spriteURL = spriteURL;
            this.type1 = type1;
            this.type2 = type2;
            this.decouvert = false;
        }
    }
}
