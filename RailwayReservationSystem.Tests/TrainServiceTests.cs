using Moq;
using NUnit.Framework;
using RailwayReservationSystem.DTO;
using RailwayReservationSystem.Interfaces;
using RailwayReservationSystem.Models;
using RailwayReservationSystem.Services;

namespace RailwayReservationSystem.Tests
{
    [TestFixture]
    public class TrainServiceTests
    {
        private Mock<ITrainRepository> _mockTrainRepo=null!;
        private TrainService _trainService=null!;

        [SetUp]
        public void Setup()
        {
            _mockTrainRepo = new Mock<ITrainRepository>();
            _trainService = new TrainService(_mockTrainRepo.Object);
        }

        [Test]
        public async Task GetTicketFareAsync_ValidTrainId_ReturnsFare()
        {
            // Arrange
            var trainId = 1;
            var expectedFare = 150.50m;
            _mockTrainRepo.Setup(repo => repo.GetTrainByIdAsync(trainId))
                          .ReturnsAsync(new Train { TrainId = trainId, Fare = expectedFare });

            // Act
            var actualFare = await _trainService.GetTicketFareAsync(trainId);

            // Assert
            Assert.That(actualFare, Is.EqualTo(expectedFare));
        }

        [Test]
        public void GetTicketFareAsync_InvalidTrainId_ThrowsException()
        {
            // Arrange
            var trainId = 99;
            _mockTrainRepo.Setup(repo => repo.GetTrainByIdAsync(trainId))
                          .ReturnsAsync((Train?)null);

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(() => _trainService.GetTicketFareAsync(trainId));
            Assert.That(ex.Message, Is.EqualTo("Train not found"));
        }

        [Test]
        public async Task SearchTrainsAsync_ReturnsMatchingTrains()
        {
            // Arrange
            var source = "CityA";
            var destination = "CityB";
            var expectedTrains = new List<Train> { new Train { TrainId = 1, Source = source, Destination = destination } };
            _mockTrainRepo.Setup(repo => repo.SearchTrainsAsync(source, destination))
                          .ReturnsAsync(expectedTrains);

            // Act
            var result = await _trainService.SearchTrainsAsync(source, destination);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result.First().Source, Is.EqualTo(source));
        }
    }
}
