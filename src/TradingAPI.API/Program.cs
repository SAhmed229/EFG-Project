using Serilog;
using TradingAPI.Application;
using TradingAPI.Infrastructure;
using TradingAPI.Infrastructure.Data;
using TradingAPI.API.Middleware;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/trading-api-.log", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Layer DI
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// API services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Response caching
builder.Services.AddResponseCaching();

// Rate limiting
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                AutoReplenishment = true,
                PermitLimit = 200,
                Window = TimeSpan.FromSeconds(1)
            }));

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsJsonAsync(
            new { message = "Rate limit exceeded. Try again later." }, token);
    };
});

var app = builder.Build();

// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseRateLimiter();
app.UseResponseCaching();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

// Auto-migrate on startup (dev only)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TradingDbContext>();
    await db.Database.MigrateAsync();

    // Seed stocks if table is empty
    if (!await db.Stocks.AnyAsync())
    {
        db.Stocks.AddRange(
            new TradingAPI.Domain.Entities.Stock { Symbol = "AAPL", Name = "Apple Inc.", LastPrice = 175.00m, DayHigh = 175.00m, DayLow = 175.00m },
            new TradingAPI.Domain.Entities.Stock { Symbol = "MSFT", Name = "Microsoft Corporation", LastPrice = 380.00m, DayHigh = 380.00m, DayLow = 380.00m },
            new TradingAPI.Domain.Entities.Stock { Symbol = "GOOGL", Name = "Alphabet Inc.", LastPrice = 140.00m, DayHigh = 140.00m, DayLow = 140.00m },
            new TradingAPI.Domain.Entities.Stock { Symbol = "TSLA", Name = "Tesla Inc.", LastPrice = 250.00m, DayHigh = 250.00m, DayLow = 250.00m },
            new TradingAPI.Domain.Entities.Stock { Symbol = "AMZN", Name = "Amazon.com Inc.", LastPrice = 185.00m, DayHigh = 185.00m, DayLow = 185.00m }
        );
        await db.SaveChangesAsync();
    }
}

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }
