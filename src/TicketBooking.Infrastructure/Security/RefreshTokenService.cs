using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using TicketBooking.Application.Identity.Interfaces;

namespace TicketBooking.Infrastructure.Security
{
    public class RefreshTokenService : IRefreshTokenService
    {
        public string Generate()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        public string Hash(string token)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(bytes);
        }
    }
}
