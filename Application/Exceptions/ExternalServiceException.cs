namespace AuthService.Application.Exceptions;

public class ExternalServiceException : Exception
{
    public string ErrorCode { get; }

    public ExternalServiceException(
        string message,
        string errorCode = ErrorCodes.ExternalApiError)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public ExternalServiceException(
        string message,
        Exception innerException,
        string errorCode = ErrorCodes.ExternalApiError)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}