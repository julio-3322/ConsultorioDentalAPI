using System.ComponentModel.DataAnnotations;

namespace ConsultorioDentalAPI.Models
{
    public class Paciente
    {
        [Key]
        public int PacienteID { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string Telefono { get; set; }
        public string Email { get; set; }
    }
}
