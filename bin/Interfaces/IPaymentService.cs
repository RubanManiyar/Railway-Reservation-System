namespace RailwayReservationSystem.Interfaces
{
    public interface IPaymentService
    {
        Task<string> ProcessPaymentAsync(int reservationId, decimal amount, string stripeToken);
    }
}
