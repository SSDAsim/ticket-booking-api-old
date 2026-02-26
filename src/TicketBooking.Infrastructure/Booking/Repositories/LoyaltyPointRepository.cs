using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TicketBooking.Domain.Booking.Entity;
using TicketBooking.Domain.Booking.Repositories;
using TicketBooking.Infrastructure.Database;

namespace TicketBooking.Infrastructure.Booking.Repositories
{
    public class LoyaltyPointRepository : ILoyaltyPointRepository
    {
        private readonly TicketBookingDbContext _context;

        public LoyaltyPointRepository(TicketBookingDbContext context)
        {
            _context = context;
        }

        public async Task<LoyaltyPoint?> AddAsync(LoyaltyPoint loyaltyPoint)
        {
            _context.LoyaltyPoints.Add(loyaltyPoint);
            await _context.SaveChangesAsync();
            return loyaltyPoint;
        }

        public async Task DeleteAsync(LoyaltyPoint loyaltyPoint)
        {
            _context.LoyaltyPoints.Remove(loyaltyPoint);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByTicketIdAsync(long ticketId)
        {
            return await _context.LoyaltyPoints.AnyAsync(x => x.TicketId == ticketId);
        }

        public async Task<IEnumerable<LoyaltyPoint>> GetAllAsync()
        {
            return await _context.LoyaltyPoints
                .AsNoTracking() // read-only, better performance
                .ToListAsync();
        }

        public async Task<LoyaltyPoint?> GetByIdAsync(long id)
        {
            return await _context.LoyaltyPoints.FindAsync(id);
        }

        public async Task<LoyaltyPoint?> UpdateAsync(LoyaltyPoint loyaltypoint)
        {
            _context.LoyaltyPoints.Update(loyaltypoint);
            await _context.SaveChangesAsync();
            return loyaltypoint;
        }
    }
}
