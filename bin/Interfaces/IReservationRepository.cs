using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Interfaces
{
    public interface IReservationRepository
    {
        Task<Reservation> AddReservationAsync(Reservation reservation);
        Task<Reservation?> GetReservationByIdAsync(int id);
        Task<Reservation?> GetReservationByPnrAsync(string pnr);
        Task<Reservation> UpdateReservationAsync(Reservation reservation);
        Task<int> GetBookedSeatsCountAsync(int trainId, DateTime journeyDate);
    }
}
