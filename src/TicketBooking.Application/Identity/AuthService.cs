using TicketBooking.Application.DTOs;
using TicketBooking.Application.Identity.DTOs;
using TicketBooking.Application.Identity.Interfaces;
using TicketBooking.Domain.Identity.Entity;
using TicketBooking.Domain.Identity.Repositories;



namespace TicketBooking.Application.Identity;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IRefreshTokenService _refreshTokenService;

    public AuthService(
        IUserRepository userRepository,
        IJwtService jwtService,
        IRefreshTokenRepository refreshTokenRepository,
        IRefreshTokenService refreshTokenService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
        _refreshTokenRepository = refreshTokenRepository;
        _refreshTokenService = refreshTokenService;
    }

    public async Task<AuthResponse> ExternalLoginAsync(ExternalLoginRequest request)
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

        var accessToken = _jwtService.GenerateToken(user);

        var rawRefreshToken = _refreshTokenService.Generate();
        var hash = _refreshTokenService.Hash(rawRefreshToken);

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = hash,
            ExpiryDate = DateTime.UtcNow.AddDays(7)
        };

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = rawRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30)
        };
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var hash = _refreshTokenService.Hash(refreshToken);

        var token = await _refreshTokenRepository.GetByHashAsync(hash);

        if (token == null)
            return;

        token.IsRevoked = true;
        token.RevokedAt = DateTime.UtcNow;

        await _refreshTokenRepository.SaveChangesAsync();
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken)
    {
        var hash = _refreshTokenService.Hash(refreshToken);

        var existingToken = await _refreshTokenRepository.GetByHashAsync(hash);

        if (existingToken == null || existingToken.ExpiryDate < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid refresh token.");

        existingToken.IsRevoked = true;
        existingToken.RevokedAt = DateTime.UtcNow;

        var user = await _userRepository.GetByIdAsync(existingToken.UserId)
            ?? throw new UnauthorizedAccessException("User not found.");

        var newAccessToken = _jwtService.GenerateToken(user);

        var newRawRefreshToken = _refreshTokenService.Generate();
        var newHash = _refreshTokenService.Hash(newRawRefreshToken);

        var newRefreshToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newHash,
            ExpiryDate = DateTime.UtcNow.AddDays(7)
        };

        await _refreshTokenRepository.AddAsync(newRefreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRawRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30)
        };
    }
}

