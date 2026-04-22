namespace AuthService.Application.DTOs;

public class HashPasswordRequest
{
    /// <summary>
    /// Contraseña a hashear
    /// </summary>
    public string Password { get; set; } = null!;
}