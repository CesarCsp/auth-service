namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;
using AuthService.Application.Exceptions;
using AuthService.Domain.Repositories;
using AuthService.Domain.Services;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Web;

public interface IRefreshTokenUseCase
{
    Task<AuthResponse> ExecuteAsync(string refreshToken);
}

public class RefreshTokenUseCase : IRefreshTokenUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly IRedisService _redisService;
    private readonly ILogger<RefreshTokenUseCase> _logger;

    public RefreshTokenUseCase(
        IUserRepository userRepository,
        IIdentityService identityService,
        ITokenService tokenService,
        IRefreshTokenHasher refreshTokenHasher,
        IRedisService redisService,
        ILogger<RefreshTokenUseCase> logger)
    {
        _userRepository = userRepository;
        _identityService = identityService;
        _tokenService = tokenService;
        _refreshTokenHasher = refreshTokenHasher;
        _redisService = redisService;
        _logger = logger;
    }

    public async Task<AuthResponse> ExecuteAsync(string refreshToken)
    {


            // 1️⃣ Validar token presente
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
            throw new ValidationException("Refresh token requerido", "REFRESH_TOKEN_REQUIRED");
             }

            // 2️⃣ Decodificar URL


            var decodedRefreshToken = HttpUtility.UrlDecode(refreshToken);

            // 3️⃣ Hashear token


            var hashedRefreshToken = _refreshTokenHasher.HashRefreshToken(decodedRefreshToken);


            // 4️⃣ Obtener metadata desde Redis
            var tokenMetadata = await _redisService.GetRefreshTokenMetadataAsync(hashedRefreshToken);
            if (tokenMetadata == null)
            {
            throw new AuthenticationException("Refresh token inválido o expirado", "INVALID_REFRESH_TOKEN");

        }

            // 6️⃣ Obtener usuario + identidad en UNA SOLA QUERY
            if (!Guid.TryParse(tokenMetadata.UserId, out var userId))
            {
            throw new AuthenticationException("Usuario inválido", "INVALID_USER");
        }

            var userWithIdentity = await _userRepository.GetUserWithIdentityAsync(userId);
            if (userWithIdentity == null)
            {
            throw new NotFoundException("Usuario no encontrado", "USER_NOT_FOUND");
        }

            // ✅ Validar que el usuario esté activo
            if (!userWithIdentity.Active)
            {
            throw new AuthorizationException("Usuario inactivo", "USER_INACTIVE");
        }


            // 7️⃣ Procesar identidad (sin consultas adicionales a BD)

            var identityData = _identityService.ProcessIdentityData(userWithIdentity.IdentityData);
            var scopes = identityData.scopes;
            var scopesJwt = identityData.scopesJwt;

            // 8️⃣ Generar nuevo JWT
 
            var newAccessToken = _tokenService.GenerateAccessToken(userWithIdentity.UserId, scopesJwt);


            // 9️⃣ Eliminar token anterior
            await _redisService.DeleteRefreshTokenAsync(hashedRefreshToken);



            // 🔟 Generar nuevo refresh token
        
            var newOpaqueRefreshToken = _refreshTokenHasher.GenerateOpaqueRefreshToken();
            var newHashedRefreshToken = _refreshTokenHasher.HashRefreshToken(newOpaqueRefreshToken);
           
            await _redisService.SaveRefreshTokenAsync(
                newHashedRefreshToken,
                userWithIdentity.Id.ToString(),
                scopesJwt,
                expiryDays: 1);
      

        



            return new AuthResponse
            {
                Success = true,
                UserId = userWithIdentity.UserId,
                Email = userWithIdentity.Email,
                UserName = userWithIdentity.Username,
                Identity = scopes,
                Message = "Token refrescado exitosamente",
                AccessToken = newAccessToken,
                RefreshToken = newOpaqueRefreshToken
            };
        }
    
 
 
}