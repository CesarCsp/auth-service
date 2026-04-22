namespace AuthService.Application.DTOs;

public class CreateUserResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public int? ErrorCode { get; set; }
    public string? UserId { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; }

}