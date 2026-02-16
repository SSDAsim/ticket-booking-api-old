using TicketBooking.Application.DTOs;


namespace TicketBooking.Application.Interfaces;

public interface IAuthService
{
    Task<string> ExternalLoginAsync(ExternalLoginRequest request);
}
