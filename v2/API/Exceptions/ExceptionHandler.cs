namespace API.Exceptions;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

public class ExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ExceptionHandler> _logger;

    public ExceptionHandler(ILogger<ExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails response = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "The server encountered an unexpected error."
        };

        httpContext.Response.StatusCode = response.Status.Value;

        _logger.LogError(exception, "Unhandled Exception: {msg}", exception.Message);

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}