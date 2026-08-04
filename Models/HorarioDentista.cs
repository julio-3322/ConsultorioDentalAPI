using System.ComponentModel.DataAnnotations;

namespace ConsultorioDentalAPI.Models
{
    public class HorarioDentista
    {
        [Key]
        public int HorarioID { get; set; }

        [Required]
        public int DentistaID { get; set; }

        [Required]
        public DayOfWeek Dia { get; set; }

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }
    }
}
