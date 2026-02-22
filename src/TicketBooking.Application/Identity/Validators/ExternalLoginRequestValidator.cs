using FluentValidation;
using TicketBooking.Application.DTOs;

namespace TicketBooking.Application.Identity.Validators
{
    public class ExternalLoginRequestValidator
    : AbstractValidator<ExternalLoginRequest>
    {
        public ExternalLoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(x => x.Provider)
                .NotEmpty().WithMessage("Provider is required.");

            RuleFor(x => x.ProviderId)
                .NotEmpty().WithMessage("ProviderId is required.");
        }
    }
}
