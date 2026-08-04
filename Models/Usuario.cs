using System.ComponentModel.DataAnnotations;

namespace ConsultorioDentalAPI.Models
{
    public class Usuario
    {
        public int UsuarioID { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }
    }
}
