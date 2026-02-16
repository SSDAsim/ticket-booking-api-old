using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketBooking.Application.Identity;
using TicketBooking.Domain.Identity;
using TicketBooking.Infrastructure.Security;

namespace TicketBooking.Infrastructure.Identity
{
    public static class IdentityModule
    {
        public static IServiceCollection AddIdentityModule(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Repository
            services.AddScoped<IUserRepository, UserRepository>();

            // JWT
            services.AddScoped<IJwtService, JwtService>();

            // Application service
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
