using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayReservationSystem.Models
{
    public class Train
    {
        [Key]
        public int TrainId { get; set; }

        [Required]
        public string TrainName { get; set; } = string.Empty;

        [Required]
        public string Source { get; set; } = string.Empty;

        [Required]
        public string Destination { get; set; } = string.Empty;

        [Required]
        public DateTime DepartureTime { get; set; }

        [Required]
        public DateTime ArrivalTime { get; set; }

        [Required]
        public int TotalSeats { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Fare { get; set; }
    }
}
