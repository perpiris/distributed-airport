using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace DistributedAirport.Api.ExceptionHandling;

/// <summary>
/// Gives every ProblemDetails response an "errorCode" extension and a "type" URI made from that code.
/// It runs for all ProblemDetails: status code pages, the exception handler and MVC validation errors.
/// </summary>
internal static class ProblemDetailsCustomizer
{
    private const string ErrorCodeExtension = "errorCode";
    private const string TypeBaseUri = "https://errors.distributed-airport/";

    public static void Customize(ProblemDetailsContext context)
    {
        ProblemDetails problemDetails = context.ProblemDetails;

        // Keep an error code that is already set, for example by the exception handler.
        // Otherwise, make a generic one from the status code: 404 gives "NOT_FOUND".
        if (!problemDetails.Extensions.TryGetValue(ErrorCodeExtension, out object? value) || value is not string errorCode)
        {
            errorCode = ToErrorCode(problemDetails.Status ?? context.HttpContext.Response.StatusCode);
            problemDetails.Extensions[ErrorCodeExtension] = errorCode;
        }

        // "NOT_FOUND" gives "https://errors.distributed-airport/not-found".
        problemDetails.Type = TypeBaseUri + errorCode.Replace('_', '-').ToLowerInvariant();
    }

    private static string ToErrorCode(int statusCode)
    {
        string reasonPhrase = ReasonPhrases.GetReasonPhrase(statusCode);

        return string.IsNullOrEmpty(reasonPhrase)
            ? "UNKNOWN_ERROR"
            : reasonPhrase.Replace(' ', '_').Replace('-', '_').ToUpperInvariant();
    }
}
