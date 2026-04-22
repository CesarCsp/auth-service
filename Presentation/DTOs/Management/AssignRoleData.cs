namespace AuthService.Presentation.DTOs.Management;

/// <summary>
/// Datos de la asignación de rol
/// </summary>
public class AssignRoleData
{
    public Guid IdUser { get; set; }
    public Guid IdApp { get; set; }
    public Guid IdRole { get; set; }
}