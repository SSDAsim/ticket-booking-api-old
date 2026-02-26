
namespace TicketBooking.Application.Booking.LoyaltyPoints.DTOs
{
    public class LoyaltyPointsResponse
    {
        public long Id { get; set; }
        public long TicketId { get; set; }
        public int Points { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
