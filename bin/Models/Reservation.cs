using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RailwayReservationSystem.Models
{
    public class Reservation
    {
        [Key]
        public int ReservationId { get; set; }

        [Required]
        public string PNR { get; set; } = string.Empty;

        [Required]
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }

        [Required]
        public int TrainId { get; set; }
        [ForeignKey("TrainId")]
        public Train? Train { get; set; }

        [Required]
        public DateTime JourneyDate { get; set; }

        [Required]
        public string SeatNumber { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = string.Empty; 
    }
}
