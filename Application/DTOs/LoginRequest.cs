namespace AuthService.Application.DTOs;

public class LoginRequest
{
    public string UserId { get; set; } = null!;
    public string Password { get; set; } = null!;
}