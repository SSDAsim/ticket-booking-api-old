using TicketBooking.Domain.Booking.Entity;

namespace TicketBooking.Domain.Booking.Repositories
{
    public interface ILoyaltyPointRepository
    {
        // Get by id 
        Task<LoyaltyPoint?> GetByIdAsync(long id);

        // Get All Loyalty Points
        Task<IEnumerable<LoyaltyPoint>> GetAllAsync();

        // Add Loyalty Point
        Task<LoyaltyPoint?> AddAsync(LoyaltyPoint loyaltyPoint);

        // Update Loyalty Point
        Task<LoyaltyPoint?> UpdateAsync(LoyaltyPoint loyaltypoint);

        // Delete Loyalty Point
        Task DeleteAsync(LoyaltyPoint loyaltyPoint);

        // Check if ticketId already exists
        Task<bool> ExistsByTicketIdAsync(long id);
    }
}
