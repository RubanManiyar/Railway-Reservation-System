using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using RailwayReservationSystem.Services;

namespace RailwayReservationSystem.Tests
{
    [TestFixture]
    public class PaymentServiceTests
    {
        private Mock<IConfiguration> _mockConfig=null!;
        private PaymentService _paymentService=null!;

        [SetUp]
        public void Setup()
        {
            _mockConfig = new Mock<IConfiguration>();
            
            _mockConfig.Setup(c => c["Stripe:SecretKey"]).Returns("sk_test_dummy");
            _paymentService = new PaymentService(_mockConfig.Object);
        }

        [Test]
        public void ProcessPaymentAsync_WithDummyToken_FailsOrThrows_BecauseNoRealStripe()
        {
            
            var ex = Assert.ThrowsAsync<Exception>(() => _paymentService.ProcessPaymentAsync(1, 100m, "tok_visa"));
            Assert.That(ex!.Message.Contains("Payment processing failed"), Is.True);
        }
    }
}
