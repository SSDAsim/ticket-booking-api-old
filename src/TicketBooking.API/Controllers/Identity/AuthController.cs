using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using TicketBooking.API.Contracts.Auth;
using TicketBooking.Application.DTOs;
using TicketBooking.Application.Identity.Interfaces;


namespace TicketBooking.API.Controllers.Identity;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthService authService,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    // POST: api/auth/external-login
    [HttpPost("external-login")]
    public async Task<IActionResult> ExternalLogin(
        [FromBody] ExternalLoginRequest request)
    {
        //  _logger.LogInformation("External login attempt for {Email}", request.Email);

        //        var result = await _authService.ExternalLoginAsync(request);
        throw new InvalidOperationException("Test system failure.");

        // return Ok();
    }

    // POST: api/auth/refresh
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshRequest request)
    {
        _logger.LogInformation("Token refresh requested.");

        var result = await _authService.RefreshAsync(request.RefreshToken);

        return Ok(result);
    }

    // POST: api/auth/logout
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutRequest request)
    {
        _logger.LogInformation("Logout requested.");

        await _authService.LogoutAsync(request.RefreshToken);

        return NoContent();
    }
}
