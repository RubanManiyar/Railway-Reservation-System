namespace RailwayReservationSystem.DTO
{
    public class TrainDTO
    {
        public int TrainId { get; set; }
        public string TrainName { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public int TotalSeats { get; set; }
        public decimal Fare { get; set; }
    }
}
