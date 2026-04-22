namespace AuthService.Application.DTOs;

public class CreateUserRequest
{
    /// <summary>
    /// ID externo del usuario (ej: ID de otra plataforma)
    /// </summary>
    public string UserId { get; set; } = null!;

    /// <summary>
    /// Nombre de usuario único
    /// </summary>
    public string Username { get; set; } = null!;

    /// <summary>
    /// Email del usuario
    /// </summary>
    public string Email { get; set; } = null!;

    /// <summary>
    /// Contraseña sin hashear (se hashea antes de guardar)
    /// </summary>
    public string Password { get; set; } = null!;
}