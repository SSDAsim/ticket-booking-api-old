using FluentValidation;
using Serilog;
using Serilog.Sinks.MSSqlServer;
using System.Collections.ObjectModel;
using System.Data;
using TicketBooking.API.Filters;
using TicketBooking.API.Middleware;
using TicketBooking.Application.Booking.LoyaltyPoints;
using TicketBooking.Application.Booking.LoyaltyPoints.Interfaces;
using TicketBooking.Application.Booking.LoyaltyPoints.Validators;
using TicketBooking.Domain.Booking.Repositories;
using TicketBooking.Infrastructure.Booking.Repositories;
using TicketBooking.Infrastructure.Database;
using TicketBooking.Infrastructure.Identity.Repositories;
var builder = WebApplication.CreateBuilder(args);

// Configure Serilog from appsettings
builder.Host.UseSerilog((context, services, loggerConfig) =>
{
    var config = context.Configuration;
    var apiLoggingSection = config.GetSection("ApiLogging");
    bool logToConsole = apiLoggingSection.GetValue<bool>("LogToConsole");
    bool logToDatabase = apiLoggingSection.GetValue<bool>("LogToDatabase");
    bool logToFile = apiLoggingSection.GetValue<bool>("LogToFile");

    loggerConfig
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Information)
        .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
        .MinimumLevel.Override("System", Serilog.Events.LogEventLevel.Warning)
        .Enrich.FromLogContext();

        // Console
         if (logToConsole)
         {
            loggerConfig.WriteTo.Console(
                outputTemplate:
               "[{Timestamp:HH:mm:ss} {Level:u3}] " +
               "Trace:{TraceId} " +
               "Server:{ServerIp}:{ServerPort} Client:{ClientIp} " +
               "{Message:lj} (Elapsed:{ElapsedMs} ms){NewLine}{Exception}"
            );
        }
    if (logToFile)
    {

        // File
        loggerConfig.WriteTo.Async(a => a.File(
      path: @"logs\log-.txt",
      rollingInterval: RollingInterval.Day,
      retainedFileCountLimit: 14,
      fileSizeLimitBytes: 50_000_000,      // 50 MB per file
      rollOnFileSizeLimit: true,           // Roll when size limit reached
      shared: true,
      flushToDiskInterval: TimeSpan.FromSeconds(5)
  ));
    }
    if (logToDatabase)
    {
        // SQL column mapping
        var columnOptions = new ColumnOptions
        {
            AdditionalColumns = new Collection<SqlColumn>
        {
            new SqlColumn("ElapsedMs", SqlDbType.Int)
            {
                PropertyName = "ElapsedMs",
                AllowNull = true
            },
          new SqlColumn("TraceId", SqlDbType.NVarChar)
            {
                PropertyName = "TraceId",
                DataLength = 50,
                AllowNull = true
            },
            new SqlColumn("OccurredAtUtc", SqlDbType.DateTime2)
            {
                PropertyName = "OccurredAtUtc",
                AllowNull = true
            },
           new SqlColumn("ClientIp", SqlDbType.NVarChar)
            {
                PropertyName = "ClientIp",
                DataLength = 45,
                AllowNull = true
            },
            new SqlColumn("RequestBody", SqlDbType.NVarChar)
        {
            PropertyName = "RequestBody",
            DataLength = -1,   // NVARCHAR(MAX)
            AllowNull = true
        },
        new SqlColumn("ResponseBody", SqlDbType.NVarChar)
        {
            PropertyName = "ResponseBody",
            DataLength = -1,   // NVARCHAR(MAX)
            AllowNull = true
        }
        }
        };


        // SQL sink (ONLY ONE)
        loggerConfig.WriteTo.MSSqlServer(
            context.Configuration.GetConnectionString("Default"),
            new MSSqlServerSinkOptions
            {
               
                TableName = "ApiLogs",
                AutoCreateSqlTable = true,
                BatchPostingLimit = 50,
                BatchPeriod = TimeSpan.FromSeconds(5)

            },
            columnOptions: columnOptions
        );
    }
});

// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

builder.Services
    .AddDatabaseModule(builder.Configuration)
    .AddIdentityModule(builder.Configuration)
    .AddBookingModule(builder.Configuration);
    
// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddValidatorsFromAssemblyContaining<AddLoyaltyPointsRequestValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



//Middlewares
app.UseMiddleware<GlobalExceptionMiddleware>();
//app.UseSerilogRequestLogging();
app.UseMiddleware<RequestResponseLoggingMiddleware>();



app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () =>
{
    Log.Information("Test endpoint hit.");
    return "Hello";
});

app.Run();
