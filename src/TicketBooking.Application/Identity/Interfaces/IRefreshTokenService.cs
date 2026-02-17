using System;
using System.Collections.Generic;
using System.Text;

namespace TicketBooking.Application.Identity.Interfaces
{
    public interface IRefreshTokenService
    {
        string Generate();
        string Hash(string token);
    }
}
