namespace RailwayReservationSystem.DTO
{
    public class ReservationDTO
    {
        public int TrainId { get; set; }
        public int UserId { get; set; }
        public DateTime JourneyDate { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        
        
    }
}
