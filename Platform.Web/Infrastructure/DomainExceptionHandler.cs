using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Platform.Domain.Exceptions;

namespace Platform.Web.Infrastructure;

public sealed class DomainExceptionHandler : IExceptionHandler
{
    private readonly ILogger<DomainExceptionHandler> _logger;

    public DomainExceptionHandler(ILogger<DomainExceptionHandler> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var result = exception switch
        {
            NotFoundException notFoundException => HandleNotFoundException(httpContext, notFoundException),
            ConflictException ce => HandleConflictException(httpContext, ce),
            _ => HandleDefault(exception)
        };
        return await result;
    }

    private ValueTask<bool> HandleDefault(Exception exception)
    {
        _logger.LogError(exception, "Failed to handle exception!");
        return ValueTask.FromResult(false);
    }
    
    private async ValueTask<bool> HandleNotFoundException(HttpContext httpContext, NotFoundException exception)
    {
        var problemDetails = new ProblemDetails()
        {
            Instance = httpContext.Request.Path,
            Title = "Not Found",
            Status = StatusCodes.Status404NotFound,
            Detail = string.IsNullOrEmpty(exception.Message) ? null : exception.Message,
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.4"
        };
        httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
        await httpContext.Response.WriteAsJsonAsync(problemDetails);
        return true;
    }
    
    private async ValueTask<bool> HandleConflictException(HttpContext http, ConflictException ex)
    {
        var errors = ex.Failures
            .GroupBy(f => f.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray());

        var problem = new ProblemDetails
        {
            Instance = http.Request.Path,
            Title    = "Conflict",
            Status   = StatusCodes.Status409Conflict,
            Detail   = "The request conflicts with existing state.",
            Type     = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.8",
            Extensions =
            {
                ["errors"] = errors,
                ["code"] = ex.Failures.Select(f => f.ErrorCode).Distinct().ToArray()
            }
        };

        http.Response.StatusCode  = StatusCodes.Status409Conflict;
        http.Response.ContentType = "application/problem+json";
        await http.Response.WriteAsJsonAsync(problem);
        return true;
    }
}