namespace AuthService.Presentation.DTOs;

public class LoginResponse
{
    public bool Success { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public int? ExpiresIn { get; set; }
    public string? Message { get; set; }
    public int? ErrorCode { get; set; }
}