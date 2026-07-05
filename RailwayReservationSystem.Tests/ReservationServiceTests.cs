using Moq;
using NUnit.Framework;
using RailwayReservationSystem.DTO;
using RailwayReservationSystem.Interfaces;
using RailwayReservationSystem.Models;
using RailwayReservationSystem.Services;

namespace RailwayReservationSystem.Tests
{
    [TestFixture]
    public class ReservationServiceTests
    {
        private Mock<IReservationRepository> _mockReservationRepo=null!;
        private Mock<ITrainRepository> _mockTrainRepo=null!;
        private Mock<IUserRepository> _mockUserRepo=null!;
        private ReservationService _reservationService=null!;

        [SetUp]
        public void Setup()
        {
            _mockReservationRepo = new Mock<IReservationRepository>();
            _mockTrainRepo = new Mock<ITrainRepository>();
            _mockUserRepo = new Mock<IUserRepository>();
            _reservationService = new ReservationService(_mockReservationRepo.Object, _mockTrainRepo.Object, _mockUserRepo.Object);
        }

        [Test]
        public async Task BookTicketAsync_ValidData_ReturnsReservation()
        {
            // Arrange
            var dto = new ReservationDTO { TrainId = 1, UserId = 1, JourneyDate = DateTime.Today };
            var train = new Train { TrainId = 1, TotalSeats = 100 };
            var user = new User { UserId = 1 };

            _mockTrainRepo.Setup(repo => repo.GetTrainByIdAsync(dto.TrainId)).ReturnsAsync(train);
            _mockUserRepo.Setup(repo => repo.GetUserByIdAsync(dto.UserId)).ReturnsAsync(user);
            _mockReservationRepo.Setup(repo => repo.GetBookedSeatsCountAsync(dto.TrainId, dto.JourneyDate)).ReturnsAsync(50);
            
            _mockReservationRepo.Setup(repo => repo.AddReservationAsync(It.IsAny<Reservation>()))
                                .ReturnsAsync((Reservation r) => r); // Return the passed reservation

            // Act
            var result = await _reservationService.BookTicketAsync(dto);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.PNR.StartsWith("PNR-"), Is.True);
            Assert.That(result.Status, Is.EqualTo("Booked"));
        }

        [Test]
        public void BookTicketAsync_NoSeatsAvailable_ThrowsException()
        {
            // Arrange
            var dto = new ReservationDTO { TrainId = 1, UserId = 1, JourneyDate = DateTime.Today };
            var train = new Train { TrainId = 1, TotalSeats = 10 }; // 10 total seats
            var user = new User { UserId = 1 };

            _mockTrainRepo.Setup(repo => repo.GetTrainByIdAsync(dto.TrainId)).ReturnsAsync(train);
            _mockUserRepo.Setup(repo => repo.GetUserByIdAsync(dto.UserId)).ReturnsAsync(user);
            _mockReservationRepo.Setup(repo => repo.GetBookedSeatsCountAsync(dto.TrainId, dto.JourneyDate)).ReturnsAsync(10); // 10 booked
            
            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(() => _reservationService.BookTicketAsync(dto));
            Assert.That(ex.Message, Is.EqualTo("No seats available for this train on the selected date."));
        }

        [Test]
        public async Task CheckSeatAvailabilityAsync_SeatsAvailable_ReturnsTrue()
        {
            // Arrange
            var trainId = 1;
            var journeyDate = DateTime.Today;
            var train = new Train { TrainId = 1, TotalSeats = 50 };

            _mockTrainRepo.Setup(repo => repo.GetTrainByIdAsync(trainId)).ReturnsAsync(train);
            _mockReservationRepo.Setup(repo => repo.GetBookedSeatsCountAsync(trainId, journeyDate)).ReturnsAsync(20);

            // Act
            var isAvailable = await _reservationService.CheckSeatAvailabilityAsync(trainId, journeyDate);

            // Assert
            Assert.That(isAvailable, Is.True);
        }

        [Test]
        public async Task CheckSeatAvailabilityAsync_SeatsFull_ReturnsFalse()
        {
            // Arrange
            var trainId = 1;
            var journeyDate = DateTime.Today;
            var train = new Train { TrainId = 1, TotalSeats = 50 };

            _mockTrainRepo.Setup(repo => repo.GetTrainByIdAsync(trainId)).ReturnsAsync(train);
            _mockReservationRepo.Setup(repo => repo.GetBookedSeatsCountAsync(trainId, journeyDate)).ReturnsAsync(50);

            // Act
            var isAvailable = await _reservationService.CheckSeatAvailabilityAsync(trainId, journeyDate);

            // Assert
            Assert.That(isAvailable, Is.False);
        }
    }
}
