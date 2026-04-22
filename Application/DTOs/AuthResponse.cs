namespace AuthService.Application.DTOs;

using System.Text.Json.Serialization;

public class AuthResponse
{
    public bool Success { get; set; }

    /// <summary>
    /// Información del usuario e identidad completa
    /// Estructura: Aplicaciones → Roles → Permisos
    /// </summary>

    public string? UserId { get; set; }

    /// <summary>
    /// Email del usuario
    /// Se retorna en la respuesta JSON
    /// </summary>
    public string? Email { get; set; }
    public string? UserName { get; set; }
    public UserIdentityResponse? Identity { get; set; }
    
  
    
    public string Message { get; set; } = null!;
    
    public int? ErrorCode { get; set; }

    /// <summary>
    /// 🍪 Access Token (JWT) - INTERNO
    /// Se usa SOLO para establecer en cookies seguras
    /// NO se serializa en la respuesta JSON por seguridad
    /// </summary>
    [JsonIgnore]
    public string? AccessToken { get; set; }

    /// <summary>
    /// 🍪 Refresh Token (Opaco) - INTERNO
    /// Se usa SOLO para establecer en cookies seguras
    /// NO se serializa en la respuesta JSON por seguridad
    /// </summary>
    [JsonIgnore]
    public string? RefreshToken { get; set; }
}