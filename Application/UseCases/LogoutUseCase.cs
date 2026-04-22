namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;
using AuthService.Domain.Services;
using Microsoft.Extensions.Logging;
using System.Web;

public class LogoutUseCase : ILogoutUseCase
{
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly IRedisService _redisService;
    private readonly ILogger<LogoutUseCase> _logger;

    public LogoutUseCase(
        IRefreshTokenHasher refreshTokenHasher,
        IRedisService redisService,
        ILogger<LogoutUseCase> logger)
    {
        _refreshTokenHasher = refreshTokenHasher;
        _redisService = redisService;
        _logger = logger;
    }

    public async Task<LogoutResponse> ExecuteAsync(string? refreshToken)
    {
        _logger.LogInformation("🚪 Iniciando proceso de logout...");

        // 1️⃣ Si no hay token → OK
        if (string.IsNullOrWhiteSpace(refreshToken))
        {

            return new LogoutResponse
            {
                Success = true,
                Message = "Logout exitoso (sin token para invalidar)",
                TokenInvalidated = false
            };
        }

        // 2️⃣ Decodificar
        var decodedRefreshToken = HttpUtility.UrlDecode(refreshToken);

        // 3️⃣ Hashear
        var hashedRefreshToken = _refreshTokenHasher.HashRefreshToken(decodedRefreshToken);

        // 4️⃣ Verificar si existe
        bool wasInvalidated = await _redisService.DeleteRefreshTokenAsync(hashedRefreshToken);

        if (wasInvalidated)
        {
            _logger.LogInformation("✅ Sesión invalidada correctamente.");
        }
        else
        {
            _logger.LogWarning("⚠️ Intento de logout con token inexistente o expirado.");
        }


        _logger.LogInformation("✅ Logout completado");

        return new LogoutResponse
        {
            Success = true,
            Message = "Logout exitoso",
            TokenInvalidated = wasInvalidated
        };
    }
}