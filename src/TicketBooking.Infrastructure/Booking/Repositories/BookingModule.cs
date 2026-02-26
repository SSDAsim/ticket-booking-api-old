using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketBooking.Application.Booking.LoyaltyPoints;
using TicketBooking.Application.Booking.LoyaltyPoints.Interfaces;
using TicketBooking.Domain.Booking.Repositories;

namespace TicketBooking.Infrastructure.Booking.Repositories
{
    public static class BookingModule
    {
        public static IServiceCollection AddBookingModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Repository
            services.AddScoped<ILoyaltyPointRepository, LoyaltyPointRepository>();
            services.AddScoped<ILoyaltyPointService, LoyaltyPointService>();

            return services;
        }
    }
}
