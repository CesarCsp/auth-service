namespace AuthService.Domain.Services;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRedisService
{
    /// <summary>
    /// Guarda un refresh token hasheado en Redis con su metadata
    /// </summary>
    Task SaveRefreshTokenAsync(string hashedRefreshToken, string userId, List<string> scopes, int expiryDays = 1);

    /// <summary>
    /// Obtiene la metadata del refresh token desde Redis
    /// </summary>
    Task<RefreshTokenMetadata?> GetRefreshTokenMetadataAsync(string hashedRefreshToken);

    /// <summary>
    /// Elimina un refresh token de Redis
    /// </summary>
    Task<bool> DeleteRefreshTokenAsync(string hashedRefreshToken);

    /// <summary>
    /// Verifica si un refresh token existe en Redis
    /// </summary>
    Task<bool> RefreshTokenExistsAsync(string hashedRefreshToken);
}

/// <summary>
/// Metadata almacenada en Redis para cada refresh token
/// </summary>
public class RefreshTokenMetadata
{
    public string UserId { get; set; } = null!;
    public List<string> scopes { get; set; } = new();
    public DateTime ExpiryDate { get; set; }
    public DateTime CreatedAt { get; set; }
}