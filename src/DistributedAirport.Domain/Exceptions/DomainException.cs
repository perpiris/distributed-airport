namespace DistributedAirport.Domain.Exceptions;

/// <summary>
/// Base class for all expected errors. The global exception handler writes the
/// <see cref="ErrorCode"/> to the ProblemDetails response.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string errorCode, ErrorType errorType, string message)
        : base(message)
    {
        ErrorCode = errorCode;
        ErrorType = errorType;
    }

    protected DomainException(string errorCode, ErrorType errorType, string message, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        ErrorType = errorType;
    }

    public string ErrorCode { get; }

    public ErrorType ErrorType { get; }
}

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden
}
