using TicketBooking.Domain.Common;

namespace TicketBooking.Domain.Booking.Entity;

public class LoyaltyPoint : BaseEntity
{
    public long Id { get; set; }
    public long TicketId { get; set; }
    public int Points { get; set; }
    public bool IsActive { get; set; }

}

