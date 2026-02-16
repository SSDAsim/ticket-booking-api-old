namespace TicketBooking.Application.DTOs;

public class ExternalLoginRequest
{
    public string Email { get; set; } = null!;
    public string Provider { get; set; } = null!;
    public string ProviderId { get; set; } = null!;
}
