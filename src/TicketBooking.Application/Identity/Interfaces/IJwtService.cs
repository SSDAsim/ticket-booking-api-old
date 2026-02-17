using TicketBooking.Domain.Identity.Entity;

namespace TicketBooking.Application.Identity.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
