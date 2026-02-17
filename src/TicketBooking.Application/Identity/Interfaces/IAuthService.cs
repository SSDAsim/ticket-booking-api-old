using TicketBooking.Application.DTOs;
using TicketBooking.Application.Identity.DTOs;


namespace TicketBooking.Application.Identity.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> ExternalLoginAsync(ExternalLoginRequest request);
    Task<AuthResponse> RefreshAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}
