using System.ComponentModel.DataAnnotations;

namespace ConsultorioDentalAPI.Models
{
    public class Dentista
    {
        [Key]
        public int DentistaID { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Especialidad { get; set; }
    }
}
