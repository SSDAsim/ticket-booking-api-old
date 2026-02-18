using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Identity.Entity;
using TicketBooking.Domain.Identity.Repositories;
using TicketBooking.Infrastructure.Database;

namespace TicketBooking.Infrastructure.Identity.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly TicketBookingDbContext _context;

        public RefreshTokenRepository(TicketBookingDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RefreshToken token)
        {
            await _context.Set<RefreshToken>().AddAsync(token);
        }

        public async Task<RefreshToken?> GetByHashAsync(string tokenHash)
        {
            return await _context.Set<RefreshToken>()
                .FirstOrDefaultAsync(x =>
                    x.TokenHash == tokenHash &&
                    !x.IsRevoked);
        }

        public async Task<List<RefreshToken>> GetUserActiveTokensAsync(long userId)
        {
            return await _context.Set<RefreshToken>()
                .Where(x =>
                    x.UserId == userId &&
                    !x.IsRevoked &&
                    x.ExpiryDate > DateTime.UtcNow)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
