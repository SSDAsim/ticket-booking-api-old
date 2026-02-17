using TicketBooking.Domain.Identity.Entity;

namespace TicketBooking.Domain.Identity.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
    Task<User?> GetByIdAsync(long userId);
}
