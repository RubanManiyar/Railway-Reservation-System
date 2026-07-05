using RailwayReservationSystem.DTO;
using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Interfaces
{
    public interface ITrainService
    {
        Task<IEnumerable<Train>> GetAllTrainsAsync();
        Task<Train?> GetTrainDetailsAsync(int trainId);
        Task<IEnumerable<Train>> SearchTrainsAsync(string source, string destination);
        Task<decimal> GetTicketFareAsync(int trainId);
        Task<Train> AddTrainAsync(TrainDTO trainDto);
        Task<Train> UpdateTrainAsync(int id, TrainDTO trainDto);
    }
}
