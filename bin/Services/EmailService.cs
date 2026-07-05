using Microsoft.Extensions.Configuration;
using RailwayReservationSystem.Interfaces;
using System.Net;
using System.Net.Mail;

namespace RailwayReservationSystem.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendBookingConfirmationAsync(string toEmail, string pnr, string trainName, DateTime journeyDate)
        {
            string subject = $"Booking Confirmation - PNR: {pnr}";
            string body = $"Dear Passenger,\n\nYour booking for {trainName} on {journeyDate.ToShortDateString()} is confirmed.\nYour PNR is {pnr}.\n\nThank you for choosing us.";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendCancellationConfirmationAsync(string toEmail, string pnr)
        {
            string subject = $"Cancellation Confirmation - PNR: {pnr}";
            string body = $"Dear Passenger,\n\nYour booking with PNR {pnr} has been cancelled successfully.\n\nThank you.";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var emailSettings = _configuration.GetSection("EmailSettings");

                using var message = new MailMessage();
                message.From = new MailAddress(emailSettings["SenderEmail"]!, emailSettings["SenderName"]);
                message.To.Add(new MailAddress(toEmail));
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = false;

                using var smtpClient = new SmtpClient(emailSettings["SmtpServer"], int.Parse(emailSettings["Port"]!))
                {
                    Credentials = new NetworkCredential(emailSettings["SenderEmail"], emailSettings["Password"]),
                    EnableSsl = true
                };

                
                await Task.CompletedTask; 
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
