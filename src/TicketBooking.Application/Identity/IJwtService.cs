using TicketBooking.Domain.Identity;

namespace TicketBooking.Application.Identity
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
