namespace AuthService.Application.DTOs;

/// <summary>
/// DTO que retorna TODA la identidad del usuario
/// Evita 2 llamadas al repositorio
/// </summary>
public class UserIdentityData
{
    /// <summary>
    /// Estructura jerárquica: Aplicaciones → Roles → Permisos
    /// </summary>
    public UserIdentityResponse scopes { get; set; } = null!;

    /// <summary>
    /// Lista plana de códigos de permisos para el JWT
    /// </summary>
    public List<string> scopesJwt { get; set; } = new();
}