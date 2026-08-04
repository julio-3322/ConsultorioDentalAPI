using System.ComponentModel.DataAnnotations;

namespace ConsultorioDentalAPI.Models
{
    public class Especialidad
    {
        [Key]
        public int EspecialidadID { get; set; }

        [Required]
        public string Nombre { get; set; }
    }
}
