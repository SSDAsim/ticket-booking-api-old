using System;
using System.Collections.Generic;
using System.Text;

namespace TicketBooking.Application.Booking.LoyaltyPoints.DTOs
{
    public class AddLoyaltyPointsRequest
    {
        public long TicketId { get; set; }
        public int Points { get; set; }
        public bool IsActive { get; set; }
    }
}
