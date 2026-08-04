using System.ComponentModel.DataAnnotations;

namespace ConsultorioDentalAPI.Models
{
    public class Consultorio
    {
        [Key]
        public int ConsultorioID { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Ubicacion { get; set; }
    }
}
