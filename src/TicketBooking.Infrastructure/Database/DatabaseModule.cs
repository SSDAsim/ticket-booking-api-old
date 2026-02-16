using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace TicketBooking.Infrastructure.Database
{
    public static class DatabaseModule
    {
        public static IServiceCollection AddDatabaseModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<TicketBookingDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("Default")));

            return services;
        }
    }
}
