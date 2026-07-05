using RailwayReservationSystem.DTO;
using RailwayReservationSystem.Interfaces;
using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly ITrainRepository _trainRepository;
        private readonly IUserRepository _userRepository;

        public ReservationService(IReservationRepository reservationRepository, ITrainRepository trainRepository, IUserRepository userRepository)
        {
            _reservationRepository = reservationRepository;
            _trainRepository = trainRepository;
            _userRepository = userRepository;
        }

        public async Task<Reservation> BookTicketAsync(ReservationDTO reservationDto)
        {
            // Ensure Train exists
            var train = await _trainRepository.GetTrainByIdAsync(reservationDto.TrainId);
            if (train == null)
                throw new Exception("Train not found.");

            // Ensure User exists
            var user = await _userRepository.GetUserByIdAsync(reservationDto.UserId);
            if (user == null)
                throw new Exception("User not found.");

            // Check if seats are available
            var bookedSeatsCount = await _reservationRepository.GetBookedSeatsCountAsync(reservationDto.TrainId, reservationDto.JourneyDate);
            if (bookedSeatsCount >= train.TotalSeats)
            {
                throw new Exception("No seats available for this train on the selected date.");
            }

            // Generate PNR
            string generatedPnr = GenerateUniquePNR();
            
            // Assign a simple seat number based on formula (or randomly)
            string assignedSeat = $"S-{bookedSeatsCount + 1}";

            var reservation = new Reservation
            {
                PNR = generatedPnr,
                UserId = reservationDto.UserId,
                TrainId = reservationDto.TrainId,
                JourneyDate = reservationDto.JourneyDate,
                SeatNumber = string.IsNullOrEmpty(reservationDto.SeatNumber) ? assignedSeat : reservationDto.SeatNumber,
                Status = "Booked" 
            };

            return await _reservationRepository.AddReservationAsync(reservation);
        }

        public async Task<bool> CancelTicketAsync(int reservationId)
        {
            var reservation = await _reservationRepository.GetReservationByIdAsync(reservationId);
            if (reservation == null)
            {
                throw new Exception("Reservation not found.");
            }

            if (reservation.Status == "Cancelled")
            {
                throw new Exception("Reservation is already cancelled.");
            }

            reservation.Status = "Cancelled";
            await _reservationRepository.UpdateReservationAsync(reservation);
            
            return true;
        }

        public async Task<bool> CheckSeatAvailabilityAsync(int trainId, DateTime journeyDate)
        {
            var train = await _trainRepository.GetTrainByIdAsync(trainId);
            if (train == null) return false;

            var bookedSeats = await _reservationRepository.GetBookedSeatsCountAsync(trainId, journeyDate);
            return bookedSeats < train.TotalSeats;
        }

        public async Task<Reservation?> GetReservationByPnrAsync(string pnr)
        {
            return await _reservationRepository.GetReservationByPnrAsync(pnr);
        }

        private string GenerateUniquePNR()
        {
            var random = new Random();
            string timestamp = DateTime.Now.ToString("yyMMddHHmmss");
            string randomStr = random.Next(1000, 9999).ToString();
            return $"PNR-{timestamp}-{randomStr}";
        }
    }
}
