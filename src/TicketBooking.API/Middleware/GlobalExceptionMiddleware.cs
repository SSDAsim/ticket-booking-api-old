using System.Net;
using System.Text.Json;
using TicketBooking.API.Common;
using TicketBooking.Application.Common;
using TicketBooking.Application.Common.Exceptions;


namespace TicketBooking.API.Middleware
{

    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger,
            IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var traceId = context.TraceIdentifier;

                _logger.LogError(ex,
                    "Unhandled exception occurred. TraceId: {TraceId}",
                    traceId);

                context.Response.ContentType = "application/json";

                ApiError response;

                if (ex is ValidationException validationEx)
                {
                    context.Response.StatusCode = validationEx.StatusCode;

                    response = new ApiError
                    {
                        Message = validationEx.Message,
                        ErrorCode = validationEx.ErrorCode,
                        Errors = validationEx.Errors,
                        TraceId = traceId
                    };
                }
                else if (ex is AppException appEx)
                {
                    context.Response.StatusCode = appEx.StatusCode;

                    response = new ApiError
                    {
                        Message = appEx.Message,
                        ErrorCode = appEx.ErrorCode,
                        TraceId = traceId
                    };
                }
                else
                {
                    context.Response.StatusCode = 500;

                    response = new ApiError
                    {
                        Message = _env.IsDevelopment()
                            ? ex.Message
                            : "Something went wrong. Please try again later.",
                        ErrorCode = ErrorCodes.InternalError,
                        TraceId = traceId
                    };
                }

                var json = JsonSerializer.Serialize(response);
                await context.Response.WriteAsync(json);
            }
        }


    }

}
