namespace RailwayReservationSystem.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task SendBookingConfirmationAsync(string toEmail, string pnr, string trainName, DateTime journeyDate);
        Task SendCancellationConfirmationAsync(string toEmail, string pnr);
    }
}
