using RailwayReservationSystem.DTO;
using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Interfaces
{
    public interface IReservationService
    {
        Task<Reservation> BookTicketAsync(ReservationDTO reservationDto);
        Task<bool> CancelTicketAsync(int reservationId);
        Task<Reservation?> GetReservationByPnrAsync(string pnr);
        Task<bool> CheckSeatAvailabilityAsync(int trainId, DateTime journeyDate);
    }
}
