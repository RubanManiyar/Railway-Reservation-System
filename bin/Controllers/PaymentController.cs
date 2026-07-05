using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RailwayReservationSystem.Interfaces;
using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IEmailService _emailService;
        private readonly IReservationService _reservationService;
        private readonly ITrainService _trainService;

        public PaymentController(
            IPaymentService paymentService, 
            IPaymentRepository paymentRepository, 
            IEmailService emailService,
            IReservationService reservationService,
            ITrainService trainService)
        {
            _paymentService = paymentService;
            _paymentRepository = paymentRepository;
            _emailService = emailService;
            _reservationService = reservationService;
            _trainService = trainService;
        }

        [HttpPost("process/{reservationId}")]
        public async Task<IActionResult> ProcessPayment(int reservationId, [FromQuery] decimal amount, [FromQuery] string stripeToken = "tok_visa", [FromQuery] string userEmail = "test@example.com")
        {
            try
            {
                var transactionId = await _paymentService.ProcessPaymentAsync(reservationId, amount, stripeToken);
                
                if (string.IsNullOrEmpty(transactionId))
                {
                    return BadRequest(new { Error = "Payment failed." });
                }

                
                var payment = new Payment
                {
                    ReservationId = reservationId,
                    Amount = amount,
                    PaymentStatus = "Completed",
                    TransactionId = transactionId
                };

                await _paymentRepository.AddPaymentAsync(payment);

                
                var reservation = await _reservationService.GetReservationByPnrAsync((await _reservationService.GetReservationByPnrAsync(""))?.PNR ?? ""); 
                
                await _emailService.SendBookingConfirmationAsync(userEmail, $"PNR-FOR-{reservationId}", "Train Details", DateTime.Now);

                return Ok(new { Message = "Payment successful", TransactionId = transactionId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}
