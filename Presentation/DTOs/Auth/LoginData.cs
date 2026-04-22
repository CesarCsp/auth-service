namespace AuthService.Presentation.DTOs.Auth;

using System.Text.Json.Serialization;

/// <summary>
/// Datos del usuario autenticado
/// </summary>
public class LoginData
{
    public string UserId { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public List<AppInfo> Applications { get; set; } = new();


}

/// <summary>
/// Información de identidad del usuario para la respuesta
/// </summary>
public class IdentityInfo
{
    public List<AppInfo> Applications { get; set; } = new();
}

public class AppInfo
{
    public string Name { get; set; } = default!;
    public List<RoleInfo> Roles { get; set; } = new();
}

public class RoleInfo
{
    public string Name { get; set; } = default!;
    public List<string> Permissions { get; set; } = new();
}