namespace AuthService.Presentation.DTOs;

public class UserPermissionsResponse
{
    public int UserId { get; set; }
    public List<string> Permissions { get; set; } = new List<string>();
    public bool Success { get; set; }
    public string? Message { get; set; }
}