using System;
using System.Collections.Generic;
using System.Text;

namespace TicketBooking.Application.Booking.LoyaltyPoints.DTOs
{
    public class UpdateLoyaltyPointsRequest
    {
        public int Points { get; set; }
        public bool IsActive { get; set; }
    }
}
