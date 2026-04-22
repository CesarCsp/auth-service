namespace AuthService.Domain.Services;

public interface IRefreshTokenHasher
{
    /// <summary>
    /// Genera un refresh token opaco (aleatorio)
    /// </summary>
    string GenerateOpaqueRefreshToken();

    /// <summary>
    /// Hashea un refresh token con SHA-256
    /// </summary>
    string HashRefreshToken(string refreshToken);

    /// <summary>
    /// Verifica si un token coincide con su hash SHA-256
    /// </summary>
    bool VerifyRefreshToken(string refreshToken, string hash);
}