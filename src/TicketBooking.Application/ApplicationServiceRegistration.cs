using Microsoft.Extensions.DependencyInjection;
using TicketBooking.Application.Identity;
using TicketBooking.Application.Identity.Interfaces;

namespace TicketBooking.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
