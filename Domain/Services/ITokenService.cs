namespace AuthService.Domain.Services;

public interface ITokenService
{
    /// <summary>
    /// Genera un Access Token (JWT) usando el UserId, no el Id
    /// </summary>
    string GenerateAccessToken(string userId, List<string> scopesJwt);
    
    string GenerateRefreshToken();
    
    bool VerifyPassword(string password, string hash);
    
    int GetAccessTokenExpiryMinutes();
    
    int GetRefreshTokenExpiryDays();
}