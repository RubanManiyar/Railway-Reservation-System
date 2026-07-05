using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment> AddPaymentAsync(Payment payment);
        Task<Payment?> GetPaymentByIdAsync(int id);
        Task<Payment?> GetPaymentByReservationIdAsync(int reservationId);
        Task<Payment> UpdatePaymentAsync(Payment payment);
    }
}
