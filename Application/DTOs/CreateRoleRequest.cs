namespace AuthService.Application.DTOs;

public class CreateRoleRequest
{
    /// <summary>
    /// ID de la aplicación a la cual pertenece este rol
    /// </summary>
    public Guid IdApp { get; set; }

    /// <summary>
    /// Código único del rol (ej: "ADMIN")
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// Nombre del rol
    /// </summary>
    public string RoleName { get; set; } = null!;

    /// <summary>
    /// Descripción del rol
    /// </summary>
    public string? Description { get; set; }

}