using TicketBooking.Domain.Common;

namespace TicketBooking.Domain.Entities;

public class User : AuditableEntity
{
    public long Id { get; set; }

    public string Email { get; set; } = null!;

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string Role { get; set; } = "Customer";

    public string? Provider { get; set; }

    public string? ProviderId { get; set; }

    
}
