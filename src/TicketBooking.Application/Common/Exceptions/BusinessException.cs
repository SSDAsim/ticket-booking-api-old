namespace TicketBooking.Application.Common.Exceptions
{
    public class BusinessException : AppException
    {
        public BusinessException(
            string message,
            string errorCode = ErrorCodes.BusinessRuleViolation)
            : base(message, errorCode, 400)
        {
        }
    }
}
