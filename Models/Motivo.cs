using System.ComponentModel.DataAnnotations;

namespace ConsultorioDentalAPI.Models
{
    public class Motivo
    {
        [Key]
        public int MotivoID { get; set; }

        [Required]
        public string Descripcion { get; set; }
    }
}
