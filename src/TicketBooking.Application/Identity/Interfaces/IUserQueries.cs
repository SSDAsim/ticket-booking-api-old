using TicketBooking.Application.Identity.DTOs;

namespace TicketBooking.Application.Identity.Interfaces
{
    public interface IUserQueries
    {
        Task<UserSummaryRequest?> GetUserSummaryAsync(long userId);
    }
}
