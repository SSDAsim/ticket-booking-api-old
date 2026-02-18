namespace TicketBooking.Application.Common.Exceptions
{
    public static class ErrorCodes
    {
        public const string ValidationError = "VALIDATION_ERROR";
        public const string BusinessRuleViolation = "BUSINESS_RULE_VIOLATION";
        public const string NotFound = "NOT_FOUND";
        public const string Unauthorized = "UNAUTHORIZED";
        public const string ExternalServiceError = "EXTERNAL_SERVICE_ERROR";
        public const string InternalError = "INTERNAL_ERROR";
    }
}
