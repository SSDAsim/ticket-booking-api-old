namespace TicketBooking.Application.Common.Exceptions
{
    public class ValidationException : AppException
    {
        public IDictionary<string, string[]> Errors { get; }

        public ValidationException(
            IDictionary<string, string[]> errors)
            : base("Validation failed.",
                   ErrorCodes.ValidationError,
                   400)
        {
            Errors = errors;
        }
    }
}
