namespace AuthService.Presentation.DTOs.Management;

/// <summary>
/// Datos del rol creado
/// </summary>
public class RoleData
{
    public string RoleName { get; set; } = default!;
    public string Code { get; set; } = default!;
    public Guid IdApp { get; set; }
}