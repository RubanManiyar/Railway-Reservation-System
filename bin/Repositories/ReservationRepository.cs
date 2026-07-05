using Microsoft.EntityFrameworkCore;
using RailwayReservationSystem.Data;
using RailwayReservationSystem.Interfaces;
using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly ApplicationDbContext _context;

        public ReservationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Reservation> AddReservationAsync(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();
            return reservation;
        }

        public async Task<int> GetBookedSeatsCountAsync(int trainId, DateTime journeyDate)
        {
            // Status other than "Cancelled" count towards booked seats
            return await _context.Reservations
                .Where(r => r.TrainId == trainId && r.JourneyDate.Date == journeyDate.Date && r.Status != "Cancelled")
                .CountAsync();
        }

        public async Task<Reservation?> GetReservationByIdAsync(int id)
        {
            return await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Train)
                .FirstOrDefaultAsync(r => r.ReservationId == id);
        }

        public async Task<Reservation?> GetReservationByPnrAsync(string pnr)
        {
            return await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Train)
                .FirstOrDefaultAsync(r => r.PNR == pnr);
        }

        public async Task<Reservation> UpdateReservationAsync(Reservation reservation)
        {
            _context.Reservations.Update(reservation);
            await _context.SaveChangesAsync();
            return reservation;
        }
    }
}
