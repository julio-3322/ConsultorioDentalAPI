using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsultorioDentalAPI.Models
{
    public class Servicio
    {
        [Key]
        public int ServicioID { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }
    }
}
