namespace TicketBooking.API.Common
{
    public class ApiError
    {
        public bool Success => false;
        public string Message { get; set; } = string.Empty;
        public string ErrorCode { get; set; } = string.Empty;
        public string TraceId { get; set; } = string.Empty;
        public IDictionary<string, string[]>? Errors { get; set; }
    }


}
