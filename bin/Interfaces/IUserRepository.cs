using RailwayReservationSystem.Models;

namespace RailwayReservationSystem.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User> AddUserAsync(User user);
        Task<User?> GetUserByIdAsync(int id);
    }
}
