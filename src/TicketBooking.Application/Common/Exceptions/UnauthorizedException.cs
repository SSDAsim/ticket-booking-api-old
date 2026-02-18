namespace TicketBooking.Application.Common.Exceptions
{
    public class UnauthorizedException : AppException
    {
        public UnauthorizedException(string message = "Unauthorized.")
            : base(message,
                   ErrorCodes.Unauthorized,
                   401)
        {
        }
    }
}
