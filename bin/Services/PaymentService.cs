using Microsoft.Extensions.Configuration;
using RailwayReservationSystem.Interfaces;
using Stripe;
using System;
using System.Threading.Tasks;

namespace RailwayReservationSystem.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IConfiguration _configuration;

        public PaymentService(IConfiguration configuration)
        {
            _configuration = configuration;
            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
        }

        public async Task<string> ProcessPaymentAsync(int reservationId, decimal amount, string stripeToken)
        {
            try
            {
                var options = new ChargeCreateOptions
                {
                    Amount = (long)(amount * 100), 
                    Currency = "usd",
                    Description = $"Payment for Reservation ID: {reservationId}",
                    Source = string.IsNullOrEmpty(stripeToken) ? "tok_visa" : stripeToken 
                };

                var service = new ChargeService();
                var charge = await service.CreateAsync(options);

                if (charge.Status == "succeeded")
                {
                    return charge.Id; 
                }

                return string.Empty; 
            }
            catch (Exception ex)
            {
                
                throw new Exception($"Payment processing failed: {ex.Message}");
            }
        }
    }
}
