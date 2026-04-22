namespace AuthService.Infrastructure.Redis;

using AuthService.Application.Exceptions;
using AuthService.Domain.Services;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

public class RedisService : IRedisService
{
    private readonly IDatabase _db;
    private readonly ILogger<RedisService> _logger;

    public RedisService(IConnectionMultiplexer redis, ILogger<RedisService> logger)
    {
        _db = redis.GetDatabase();
        _logger = logger;
    }

    /// <summary>
    /// Guarda refresh token en Redis usando UserId (string)
    /// Key format: refresh_token:{hashedToken}
    /// </summary>
    public async Task SaveRefreshTokenAsync(string hashedRefreshToken, string userId, List<string> scopes, int expiryDays = 1)
    {
        if (string.IsNullOrWhiteSpace(hashedRefreshToken))
            throw new ArgumentNullException(nameof(hashedRefreshToken));

        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentNullException(nameof(userId));

        try
        {
            var metadata = new RefreshTokenMetadata
            {
                UserId = userId,
                scopes = scopes,
                ExpiryDate = DateTime.UtcNow.AddDays(expiryDays),
                CreatedAt = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(metadata);
            var key = $"refresh_token:{hashedRefreshToken}";
            var expiry = TimeSpan.FromDays(expiryDays);

            var result = await _db.StringSetAsync(key, json, expiry);

            if (!result)
            {
                throw new ExternalServiceException(
                    "No se pudo guardar el refresh token en Redis",
                    ErrorCodes.RedisSaveFailed
                );
            }
        }
        catch (ExternalServiceException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error guardando refresh token en Redis");

            throw new ExternalServiceException(
                "Error en Redis al guardar token",
                ex,
                ErrorCodes.RedisError
            );
        }
    }

    public async Task<RefreshTokenMetadata?> GetRefreshTokenMetadataAsync(string hashedRefreshToken)
    {
        if (string.IsNullOrWhiteSpace(hashedRefreshToken))
            return null;

        try
        {
            var key = $"refresh_token:{hashedRefreshToken}";
            var value = await _db.StringGetAsync(key);

            if (!value.HasValue)
                return null;

            var metadata = JsonSerializer.Deserialize<RefreshTokenMetadata>(value!);

            if (metadata == null)
            {
                throw new ExternalServiceException(
                    "Error deserializando metadata",
                    ErrorCodes.RedisDeserializationError
                );
            }

            return metadata;
        }
        catch (ExternalServiceException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error obteniendo refresh token");

            throw new ExternalServiceException(
                "Error en Redis al obtener token",
                ex,
                ErrorCodes.RedisError
            );
        }
    }
    public async Task<bool> DeleteRefreshTokenAsync(string hashedRefreshToken)
    {
        if (string.IsNullOrWhiteSpace(hashedRefreshToken))
            return false;

        try
        {
            var key = $"refresh_token:{hashedRefreshToken}";
            return await _db.KeyDeleteAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error eliminando refresh token");
            return false;
            throw new ExternalServiceException(
                "Error en Redis al eliminar token",
                ex,
                ErrorCodes.RedisError
            );
           
        }
    }

    public async Task<bool> RefreshTokenExistsAsync(string hashedRefreshToken)
    {
        if (string.IsNullOrWhiteSpace(hashedRefreshToken))
            return false;

        try
        {
            var key = $"refresh_token:{hashedRefreshToken}";
            return await _db.KeyExistsAsync(key);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verificando existencia de token");

            throw new ExternalServiceException(
                "Error en Redis al verificar token",
                ex,
                ErrorCodes.RedisError
            );
        }
    }
}

