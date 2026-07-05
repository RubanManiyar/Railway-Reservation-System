using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Interfaces
{
    public interface ITrainRepository
    {
        Task<IEnumerable<Train>> GetAllTrainsAsync();
        Task<Train?> GetTrainByIdAsync(int id);
        Task<IEnumerable<Train>> SearchTrainsAsync(string source, string destination);
        Task<Train> AddTrainAsync(Train train);
        Task<Train> UpdateTrainAsync(Train train);
    }
}
