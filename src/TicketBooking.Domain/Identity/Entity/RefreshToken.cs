
using TicketBooking.Domain.Common;

namespace TicketBooking.Domain.Identity.Entity
{
    public class RefreshToken : BaseEntity
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public string TokenHash { get; set; } = null!;

        public DateTime ExpiryDate { get; set; }


        public bool IsRevoked { get; set; }
        public DateTime RevokedAt { get; set; }
    }
}
