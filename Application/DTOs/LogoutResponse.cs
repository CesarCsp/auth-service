namespace AuthService.Application.DTOs;

/// <summary>
/// Respuesta del caso de uso de Logout
/// </summary>
public class LogoutResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public bool TokenInvalidated { get; set; }
}