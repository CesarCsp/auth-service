namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;
using AuthService.Application.Exceptions;
using AuthService.Domain.Repositories;
using AuthService.Domain.Services;
using Microsoft.Extensions.Logging;

public interface ILoginWithMicrosoftUseCase
{
    Task<AuthResponse> ExecuteAsync(string microsoftToken);
}

public class LoginWithMicrosoftUseCase : ILoginWithMicrosoftUseCase
{
    private readonly IMicrosoftAuthService _microsoftAuthService;
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly IRedisService _redisService;
    private readonly ILogger<LoginWithMicrosoftUseCase> _logger;

    public LoginWithMicrosoftUseCase(
        IMicrosoftAuthService microsoftAuthService,
        IUserRepository userRepository,
        IIdentityService identityService,
        ITokenService tokenService,
        IRefreshTokenHasher refreshTokenHasher,
        IRedisService redisService,
        ILogger<LoginWithMicrosoftUseCase> logger)
    {
        _microsoftAuthService = microsoftAuthService;
        _userRepository = userRepository;
        _identityService = identityService;
        _tokenService = tokenService;
        _refreshTokenHasher = refreshTokenHasher;
        _redisService = redisService;
        _logger = logger;
    }

    public async Task<AuthResponse> ExecuteAsync(string microsoftToken)
    {
        // 1️⃣ Validar token presente
        if (string.IsNullOrWhiteSpace(microsoftToken))
        {
            throw new ValidationException("Token de Microsoft requerido", ErrorCodes.ValidationError);
        }

        // 2️⃣ Validar token de Microsoft
        var microsoftTokenInfo = await _microsoftAuthService.ValidateAndExtractTokenAsync(microsoftToken);

        if (microsoftTokenInfo == null || !microsoftTokenInfo.IsValid)
        {
            throw new AuthenticationException("Token inválido", ErrorCodes.InvalidToken);
        }
        // 3️⃣ Obtener usuario e identidad
        var userWithIdentity = await _userRepository.GetUserWithIdentityByEmailAsync(
       microsoftTokenInfo.Email?.Trim() ?? "");

        if (userWithIdentity == null)
        {
        
            throw new AuthenticationException("Usuario no registrado", ErrorCodes.UserNotFound);
        }
        if (!userWithIdentity.Active)
        {
            throw new AuthenticationException("Usuario inactivo", ErrorCodes.InvalidCredentials);
        }

        // 4️⃣ Procesar identidad
        var identityData = _identityService.ProcessIdentityData(userWithIdentity.IdentityData);

        // 5️⃣ Generar JWT
        var accessToken = _tokenService.GenerateAccessToken(userWithIdentity.UserId, identityData.scopesJwt);

        // 6️⃣ Generar refresh token
        var opaqueRefreshToken = _refreshTokenHasher.GenerateOpaqueRefreshToken();
        var hashedRefreshToken = _refreshTokenHasher.HashRefreshToken(opaqueRefreshToken);

        // 7️⃣ Guardar en Redis
        await _redisService.SaveRefreshTokenAsync(
            hashedRefreshToken,
            userWithIdentity.Id.ToString(),
            identityData.scopesJwt,
            expiryDays: 1);

        return new AuthResponse
        {
            Success = true,
            UserId = userWithIdentity.UserId,
            Email = userWithIdentity.Email,
            UserName= userWithIdentity.Username,
            Identity = identityData.scopes,
            Message = "Autenticación con Microsoft exitosa",
            AccessToken = accessToken,
            RefreshToken = opaqueRefreshToken
        };
    }
}