using TicketBooking.Application.Booking.LoyaltyPoints.DTOs;

namespace TicketBooking.Application.Booking.LoyaltyPoints.Interfaces
{
    public interface ILoyaltyPointService
    {

        Task<AddLoyaltyPointsRequest> AddLoyaltyPointsRequestAsync(AddLoyaltyPointsRequest request);
        Task<AddLoyaltyPointsRequest> UpdateLoyaltyPointsAsync(long id, UpdateLoyaltyPointsRequest request);
        Task<IEnumerable<LoyaltyPointsResponse>> GetAllAsync();
        Task DeleteAsync(long id);
    }
}
