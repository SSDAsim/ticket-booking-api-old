using TicketBooking.Domain.Identity.Entity;

namespace TicketBooking.Domain.Identity.Repositories
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);

        Task<RefreshToken?> GetByHashAsync(string tokenHash);

        Task<List<RefreshToken>> GetUserActiveTokensAsync(long userId);

        Task SaveChangesAsync();
    }
}
