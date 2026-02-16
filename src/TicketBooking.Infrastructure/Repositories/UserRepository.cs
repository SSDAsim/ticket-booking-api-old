using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Entities;
using TicketBooking.Domain.Interfaces;

using TicketBooking.Infrastructure.Database;

namespace TicketBooking.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly TicketBookingDbContext _context;

    public UserRepository(TicketBookingDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
}
