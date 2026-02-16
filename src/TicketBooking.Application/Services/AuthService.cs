using TicketBooking.Application.DTOs;
using TicketBooking.Application.Interfaces;
using TicketBooking.Domain.Entities;
using TicketBooking.Domain.Interfaces;


namespace TicketBooking.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public AuthService(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<string> ExternalLoginAsync(ExternalLoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null)
        {
            user = new User
            {
                Email = request.Email,
                Provider = request.Provider,
                ProviderId = request.ProviderId
            };

            await _userRepository.AddAsync(user);
        }

        return _jwtService.GenerateToken(user);
    }
}
