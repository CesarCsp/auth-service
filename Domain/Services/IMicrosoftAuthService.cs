namespace AuthService.Domain.Services;

public interface IMicrosoftAuthService
{
    /// <summary>
    /// Valida un token de Microsoft y extrae la información del usuario
    /// </summary>
    /// <param name="token">Token JWT de Microsoft</param>
    /// <returns>Información extraída del token (email, user ID, etc)</returns>
    Task<MicrosoftTokenInfo?> ValidateAndExtractTokenAsync(string token);
}

/// <summary>
/// Información extraída del token de Microsoft
/// </summary>
public class MicrosoftTokenInfo
{
    public string Email { get; set; } = null!;
    public string PreferredUsername { get; set; } = null!;
    public string Oid { get; set; } = null!;  // Object ID de Microsoft
    public string Name { get; set; } = null!;
    public bool IsValid { get; set; }
}