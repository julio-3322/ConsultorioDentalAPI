using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsultorioDentalAPI.Models
{
    public class Cita
    {
        [Key]
        public int CitaId { get; set; }

        [Required]
        public int PacienteID { get; set; }

        [Required]
        public int DentistaID { get; set; }

        [Required]
        public int MotivoID { get; set; }

        [Required]
        public int ServicioID { get; set; }

        [Required]
        public int ConsultorioID { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public TimeSpan Hora { get; set; }

        [Required]
        public int Duracion { get; set; } // minutos

        [NotMapped]
        public string Estado
        {
            get
            {
                var inicio = Fecha.Date + Hora;
                var fin = inicio.AddMinutes(Duracion);
                var ahora = DateTime.Now;

                if (ahora < inicio) return "Vigente";
                if (ahora >= inicio && ahora <= fin) return "En proceso";
                return "Finalizado";
            }
        }

        [NotMapped]
        public double HorasRestantes
        {
            get
            {
                var inicio = Fecha.Date + Hora;
                return (inicio - DateTime.Now).TotalHours;
            }
        }
    }
}
