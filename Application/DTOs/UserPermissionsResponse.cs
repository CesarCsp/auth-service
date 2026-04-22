namespace AuthService.Application.DTOs;

public class UserPermissionsResponse
{
    public int UserId { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public List<string> Permissions { get; set; } = new();
}