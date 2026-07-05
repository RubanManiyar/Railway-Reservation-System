using RailwayReservationSystem.DTO;
using RailwayReservationSystem.Interfaces;
using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Services
{
    public class TrainService : ITrainService
    {
        private readonly ITrainRepository _trainRepository;

        public TrainService(ITrainRepository trainRepository)
        {
            _trainRepository = trainRepository;
        }

        public async Task<Train> AddTrainAsync(TrainDTO trainDto)
        {
            var train = new Train
            {
                TrainName = trainDto.TrainName,
                Source = trainDto.Source,
                Destination = trainDto.Destination,
                DepartureTime = trainDto.DepartureTime,
                ArrivalTime = trainDto.ArrivalTime,
                TotalSeats = trainDto.TotalSeats,
                Fare = trainDto.Fare
            };

            return await _trainRepository.AddTrainAsync(train);
        }

        public async Task<IEnumerable<Train>> GetAllTrainsAsync()
        {
            return await _trainRepository.GetAllTrainsAsync();
        }

        public async Task<decimal> GetTicketFareAsync(int trainId)
        {
            var train = await _trainRepository.GetTrainByIdAsync(trainId);
            if (train == null)
                throw new Exception("Train not found");

            return train.Fare;
        }

        public async Task<Train?> GetTrainDetailsAsync(int trainId)
        {
            return await _trainRepository.GetTrainByIdAsync(trainId);
        }

        public async Task<IEnumerable<Train>> SearchTrainsAsync(string source, string destination)
        {
            return await _trainRepository.SearchTrainsAsync(source, destination);
        }

        public async Task<Train> UpdateTrainAsync(int id, TrainDTO trainDto)
        {
            var existingTrain = await _trainRepository.GetTrainByIdAsync(id);
            if (existingTrain == null)
            {
                throw new Exception("Train not found");
            }

            existingTrain.TrainName = trainDto.TrainName;
            existingTrain.Source = trainDto.Source;
            existingTrain.Destination = trainDto.Destination;
            existingTrain.DepartureTime = trainDto.DepartureTime;
            existingTrain.ArrivalTime = trainDto.ArrivalTime;
            existingTrain.TotalSeats = trainDto.TotalSeats;
            existingTrain.Fare = trainDto.Fare;

            return await _trainRepository.UpdateTrainAsync(existingTrain);
        }
    }
}
