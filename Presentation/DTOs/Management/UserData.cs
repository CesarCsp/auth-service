namespace AuthService.Presentation.DTOs.Management;

/// <summary>
/// Datos del usuario creado
/// </summary>
public class UserData
{
    public string UserId { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
}