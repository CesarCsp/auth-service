namespace AuthService.Domain.Repositories;

using AuthService.Domain.Entities;

/// <summary>
/// ⚠️ DEPRECADO: Ya no se usa esta interfaz.
/// Los refresh tokens se almacenan en Redis via IRedisService
/// </summary>
[Obsolete("Use IRedisService instead. This interface is no longer used.")]
public interface IRefreshTokenRepository
{
    Task AddRefreshTokenAsync(RefreshToken refreshToken);
    Task<RefreshToken?> GetRefreshTokenAsync(string token);
    Task RevokeRefreshTokenAsync(string token);
    Task<List<RefreshToken>> GetUserRefreshTokensAsync(Guid userId);
}