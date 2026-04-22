namespace AuthService.Infrastructure.Security;

using AuthService.Application.Exceptions;
using AuthService.Domain.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly IJwtGenerator _jwtGenerator;
    private readonly IHashService _hashService;

    public TokenService(
        IConfiguration configuration,
        IJwtGenerator jwtGenerator,
        IHashService hashService)
    {
        _configuration = configuration;
        _jwtGenerator = jwtGenerator;
        _hashService = hashService;
    }

    /// <summary>
    /// Genera Access Token usando UserId (no Id de la BD)
    /// </summary>
    public string GenerateAccessToken(string userId, List<string> scopesJwt)
    {
        return _jwtGenerator.GenerateAccessToken(userId, scopesJwt);
    }

    public string GenerateRefreshToken()
    {
        return _jwtGenerator.GenerateRefreshToken();
    }

    public bool VerifyPassword(string password, string hash)
    {
        return _hashService.VerifyPassword(password, hash);
    }

    public int GetAccessTokenExpiryMinutes()
    {
        var value = _configuration["JwtSettings:AccessTokenExpiryMinutes"];

        if (!int.TryParse(value, out var result))
        {
            throw new ExternalServiceException(
                "Configuración inválida: AccessTokenExpiryMinutes",
                ErrorCodes.ConfigurationError
            );
        }

        return result;
    }

    public int GetRefreshTokenExpiryDays()
    {
        var days = _configuration["JwtSettings:RefreshTokenExpiryDays"];
        return int.TryParse(days, out var result) ? result : 1;
    }
}