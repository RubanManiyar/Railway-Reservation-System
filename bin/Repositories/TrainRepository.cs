using Microsoft.EntityFrameworkCore;
using RailwayReservationSystem.Data;
using RailwayReservationSystem.Interfaces;
using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Repositories
{
    public class TrainRepository : ITrainRepository
    {
        private readonly ApplicationDbContext _context;

        public TrainRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Train> AddTrainAsync(Train train)
        {
            _context.Trains.Add(train);
            await _context.SaveChangesAsync();
            return train;
        }

        public async Task<IEnumerable<Train>> GetAllTrainsAsync()
        {
            return await _context.Trains.ToListAsync();
        }

        public async Task<Train?> GetTrainByIdAsync(int id)
        {
            return await _context.Trains.FindAsync(id);
        }

        public async Task<IEnumerable<Train>> SearchTrainsAsync(string source, string destination)
        {
            // Simple case-insensitive match for basic implementation
            return await _context.Trains
                .Where(t => t.Source.ToLower() == source.ToLower() && t.Destination.ToLower() == destination.ToLower())
                .ToListAsync();
        }

        public async Task<Train> UpdateTrainAsync(Train train)
        {
            _context.Trains.Update(train);
            await _context.SaveChangesAsync();
            return train;
        }
    }
}
