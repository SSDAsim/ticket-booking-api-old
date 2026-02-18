namespace TicketBooking.API.Middleware
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using System.Diagnostics;
    using System.Text;

    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;
        private readonly IConfiguration _config;

        public RequestResponseLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestResponseLoggingMiddleware> logger,
            IConfiguration config)
        {
            _next = next;
            _logger = logger;
            _config = config;
        }

        public async Task Invoke(HttpContext context)
        {
            if (!_config.GetValue<bool>("ApiLogging:Enabled"))
            {
                await _next(context);
                return;
            }
            if (context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }


            var maxBodySize = _config.GetValue<int>("ApiLogging:MaxBodySize");



            var stopwatch = Stopwatch.StartNew();
            var requestTime = DateTime.UtcNow;

            // ----- Read Request -----
            string requestBody = string.Empty;
            if (_config.GetValue<bool>("ApiLogging:LogRequestBody"))
            {
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                requestBody = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
            }

            if (requestBody.Length > maxBodySize)
            {
                requestBody = requestBody.Substring(0, maxBodySize) + "...[TRUNCATED]";
            }

            // ----- Capture Response -----
            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;
            try
            {
                await _next(context);
            }
            finally
            {

                stopwatch.Stop();

                string responseBodyText = string.Empty;
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                if (_config.GetValue<bool>("ApiLogging:LogResponseBody"))
                {
                    
                    responseBodyText = await new StreamReader(context.Response.Body).ReadToEndAsync();
                    context.Response.Body.Seek(0, SeekOrigin.Begin);
                }
                if (responseBodyText.Length > maxBodySize)
                {
                    responseBodyText = responseBodyText.Substring(0, maxBodySize) + "...[TRUNCATED]";
                }

                // ----- Log -----
                var serverIp = context.Connection.LocalIpAddress?.ToString();
                var serverPort = context.Connection.LocalPort;
                var clientIp = context.Connection.RemoteIpAddress?.ToString();
                var traceId = context.TraceIdentifier;

                using (Serilog.Context.LogContext.PushProperty("TraceId", traceId))
                using (Serilog.Context.LogContext.PushProperty("ServerIp", serverIp))
                using (Serilog.Context.LogContext.PushProperty("ServerPort", serverPort))
                using (Serilog.Context.LogContext.PushProperty("ClientIp", clientIp))
                {
                    _logger.LogInformation(
                         "HTTP {Method} {Path} | Status {StatusCode} | Duration {ElapsedMs} ms | Time {OccurredAtUtc}\nRequest: {RequestBody}\nResponse: {ResponseBody}",
                         context.Request.Method,
                         context.Request.Path,
                         context.Response.StatusCode,
                         (int)stopwatch.ElapsedMilliseconds,
                         DateTime.UtcNow,
                         requestBody,
                         responseBodyText
                     );
                }

                await responseBody.CopyToAsync(originalBodyStream);
                context.Response.Body = originalBodyStream;
            }
        }
    }

}
