public class AuthorizationException : Exception
{
    public string ErrorCode { get; }

    public AuthorizationException(string message, string errorCode = "FORBIDDEN")
        : base(message)
    {
        ErrorCode = errorCode;
    }
}