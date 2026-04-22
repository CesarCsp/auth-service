namespace AuthService.Application.DTOs;

public class AssignUserRoleRequest
{
    /// <summary>
    /// ID interno del usuario
    /// </summary>
    public Guid IdUser { get; set; }

    /// <summary>
    /// ID de la aplicación (OBLIGATORIO)
    /// </summary>
    public Guid IdApp { get; set; }

    /// <summary>
    /// ID del rol (OBLIGATORIO)
    /// </summary>
    public Guid IdRole { get; set; }

    /// <summary>
    /// Lista de IDs de permisos (OPCIONAL)
    /// </summary>
    public List<Guid>? PermissionIds { get; set; }
}