namespace MyLittleRPG.DTOs;

public class PersonnageDto
{
    public int IdPersonnage { get; set; }
    public string Nom { get; set; } = string.Empty;
    public int Niveau { get; set; }
    public int Experience { get; set; }
    public int PointsVie { get; set; }
    public int PointsVieMax { get; set; }
    public int Force { get; set; }
    public int Defense { get; set; }
    public int PositionX { get; set; }
    public int PositionY { get; set; }
    public DateTime DateCreation { get; set; }
}
