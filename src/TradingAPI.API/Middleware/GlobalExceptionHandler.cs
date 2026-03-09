using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using TradingAPI.Domain.Exceptions;

namespace TradingAPI.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        => _logger = logger;

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (statusCode, problemDetails) = exception switch
        {
            ValidationException ex => (400, new ProblemDetails
            {
                Title = "Validation Error",
                Detail = string.Join("; ", ex.Errors.Select(e => e.ErrorMessage)),
                Status = 400,
                Instance = httpContext.Request.Path
            }),
            NotFoundException ex => (404, new ProblemDetails
            {
                Title = "Not Found",
                Detail = ex.Message,
                Status = 404,
                Instance = httpContext.Request.Path
            }),
            DomainException ex => (422, new ProblemDetails
            {
                Title = "Business Rule Violation",
                Detail = ex.Message,
                Status = 422,
                Instance = httpContext.Request.Path
            }),
            _ => (500, new ProblemDetails
            {
                Title = "Internal Server Error",
                Detail = "An unexpected error occurred.",
                Status = 500,
                Instance = httpContext.Request.Path
            })
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, ct);
        return true;
    }
}
