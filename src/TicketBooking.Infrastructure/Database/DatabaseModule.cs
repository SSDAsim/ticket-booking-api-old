using System.Data;
using Microsoft.Data.SqlClient;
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
            var connectionString =
                  configuration.GetConnectionString("Default")
                  ?? throw new InvalidOperationException("Default connection string not found.");

            // EF Core
            services.AddDbContext<TicketBookingDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Dapper Connection Factory
            services.AddScoped<IDbConnection>(sp =>
                new SqlConnection(connectionString));

            return services;
        }
    }
}
