using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using TicketBooking.Application.Identity;
using TicketBooking.Application.Identity.Interfaces;
using TicketBooking.Application.Identity.Validators;
using TicketBooking.Application.Booking.LoyaltyPoints.Validators;

namespace TicketBooking.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {

            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<ExternalLoginRequestValidator>();
            services.AddValidatorsFromAssemblyContaining<AddLoyaltyPointsRequestValidator>();

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });
            services.AddScoped<IAuthService, AuthService>();


            return services;
        }
    }
}
