using DistributedAirport.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DistributedAirport.Api.ExceptionHandling;

/// <summary>
/// Converts every unhandled exception to a ProblemDetails response with an "errorCode" extension.
/// A <see cref="DomainException"/> gives its own error code and status code. Any other exception
/// gives a 500 response with a generic error code, and the exception message is not shown to the client.
/// </summary>
internal sealed partial class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails problemDetails;

        if (exception is DomainException domainException)
        {
            LogDomainException(_logger, domainException.ErrorCode, domainException);
            problemDetails = new ProblemDetails
            {
                Status = ToStatusCode(domainException.ErrorType),
                Detail = domainException.Message,
                Extensions = { ["errorCode"] = domainException.ErrorCode }
            };
        }
        else
        {
            LogUnexpectedException(_logger, exception);
            problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An unexpected error occurred.",
                Extensions = { ["errorCode"] = "UNEXPECTED_ERROR" }
            };
        }

        httpContext.Response.StatusCode = problemDetails.Status.Value;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });
    }

    private static int ToStatusCode(ErrorType errorType)
    {
        return errorType switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Request failed with error code {ErrorCode}")]
    private static partial void LogDomainException(ILogger logger, string errorCode, Exception exception);

    [LoggerMessage(Level = LogLevel.Error, Message = "Request failed with an unexpected exception")]
    private static partial void LogUnexpectedException(ILogger logger, Exception exception);
}
