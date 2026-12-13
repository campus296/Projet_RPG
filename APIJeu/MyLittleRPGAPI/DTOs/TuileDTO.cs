using MyLittleRPG.Data.Models;
using MyLittleRPG.DTOs;

namespace MyLittleRPG.DTOs;

public class TuileDto
{
    public int PositionX { get; set; }
    public int PositionY { get; set; }
    public TypeTuile TypeTuile { get; set; }
    public bool EstTraversable { get; set; }
    public bool Decouvert { get; set; }

    public InstanceMonsterDTO? Monstre { get; set; }
}
