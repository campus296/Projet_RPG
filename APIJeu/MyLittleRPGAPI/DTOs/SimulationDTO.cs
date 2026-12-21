using System.ComponentModel.DataAnnotations;

namespace MyLittleRPG.DTOs
{
    public class SimulationDTO
    {
        [Range(1,10, ErrorMessage ="Le nombre d'évènements doit être compris entre 1 et 10")]
        public int NombreEvenements { get; set; }
    }
}
