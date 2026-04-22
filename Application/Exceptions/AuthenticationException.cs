namespace AuthService.Application.Exceptions;

public class AuthenticationException : Exception
{
    public string ErrorCode { get; set; }

    public AuthenticationException(string message, string errorCode = "AUTH_ERROR")
        : base(message)
    {
        ErrorCode = errorCode;
    }
}   