namespace AuthService.Application.DTOs;

/// <summary>
/// Respuesta con la identidad completa del usuario
/// Estructura jerárquica: Aplicaciones → Roles → Permisos
/// </summary>
public class UserIdentityResponse
{
    public List<ApplicationIdentity> Applications { get; set; } = new();
}

public class ApplicationIdentity
{
    public string AppName { get; set; } = null!;
    public List<RoleIdentity> Roles { get; set; } = new();
}

public class RoleIdentity
{
    public string RoleName { get; set; } = null!;
    public List<PermissionIdentity> Permissions { get; set; } = new();
}

public class PermissionIdentity
{
    public string PermissionName { get; set; } = null!;
}