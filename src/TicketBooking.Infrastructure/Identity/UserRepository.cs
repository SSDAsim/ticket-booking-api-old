using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Identity.Entity;
using TicketBooking.Domain.Identity.Repositories;
using TicketBooking.Infrastructure.Database;

namespace TicketBooking.Infrastructure.Identity;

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

    public async Task<User?> GetByIdAsync(long id)
{
    return await _context.Users
        .FirstOrDefaultAsync(x => x.Id == id);
}

    
}
