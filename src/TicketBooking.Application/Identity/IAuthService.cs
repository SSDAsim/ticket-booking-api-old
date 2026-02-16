using TicketBooking.Application.DTOs;


namespace TicketBooking.Application.Identity;

public interface IAuthService
{
    Task<string> ExternalLoginAsync(ExternalLoginRequest request);
}
