using FluentValidation;
using TicketBooking.Application.Booking.LoyaltyPoints.DTOs;

namespace TicketBooking.Application.Booking.LoyaltyPoints.Validators
{
    public class AddLoyaltyPointsRequestValidator : AbstractValidator<AddLoyaltyPointsRequest>
    {
        public AddLoyaltyPointsRequestValidator() {

            RuleFor(x => x.Points).GreaterThan(-1).WithMessage("Points must be greater than or equal to 0");

            RuleFor(x => x.TicketId).GreaterThan(0).WithMessage("TicketId must be greater than or equal to 0");

        }
    }
}
