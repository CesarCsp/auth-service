namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;
using AuthService.Application.Exceptions;
using AuthService.Domain.Repositories;
using AuthService.Domain.Services;
using Microsoft.Extensions.Logging;

public interface ILoginWithPasswordUseCase
{
    Task<AuthResponse> ExecuteAsync(LoginRequest request);
}

public class LoginWithPasswordUseCase : ILoginWithPasswordUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenHasher _refreshTokenHasher;
    private readonly IRedisService _redisService;
    private readonly ILogger<LoginWithPasswordUseCase> _logger;

    public LoginWithPasswordUseCase(
        IUserRepository userRepository,
        IIdentityService identityService,
        ITokenService tokenService,
        IRefreshTokenHasher refreshTokenHasher,
        IRedisService redisService,
        ILogger<LoginWithPasswordUseCase> logger)
    {
        _userRepository = userRepository;
        _identityService = identityService;
        _tokenService = tokenService;
        _refreshTokenHasher = refreshTokenHasher;
        _redisService = redisService;
        _logger = logger;
    }

    public async Task<AuthResponse> ExecuteAsync(LoginRequest request)
    {
        // 1️⃣ Validar entrada
        if (string.IsNullOrWhiteSpace(request.UserId) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ValidationException(
                "Usuario y contraseña son requeridos",
                "INVALID_INPUT"
            );
        }

        // 2️⃣ Obtener usuario
        var user = await _userRepository.GetUserByUserIdAsync(request.UserId);

        if (user == null || !user.IsValidForLogin())
        {
            throw new AuthenticationException(
                "Credenciales inválidas",
                "INVALID_CREDENTIALS"
            );
        }

        // 3️⃣ Verificar contraseña
        bool passwordMatch = _tokenService.VerifyPassword(request.Password, user.PasswordHash);

        if (!passwordMatch)
        {
            throw new AuthenticationException(
                "Credenciales inválidas",
                "INVALID_CREDENTIALS"
            );
        }

        // 4️⃣ Obtener identidad
        var identityData = await _identityService.GetUserIdentityDataAsync(user);
        var scopes = identityData.scopes;
        var scopesJwt = identityData.scopesJwt;

        // 5️⃣ Generar JWT
        var accessToken = _tokenService.GenerateAccessToken(user.UserId, scopesJwt);

        // 6️⃣ Generar refresh token
        var opaqueRefreshToken = _refreshTokenHasher.GenerateOpaqueRefreshToken();

        // 7️⃣ Hashear refresh token
        var hashedRefreshToken = _refreshTokenHasher.HashRefreshToken(opaqueRefreshToken);

        // 8️⃣ Guardar en Redis
        await _redisService.SaveRefreshTokenAsync(
            hashedRefreshToken,
            user.Id.ToString(),
            scopesJwt,
            expiryDays: 1);

        // 9️⃣ Actualizar último login
        user.UpdateLastLogin();
        await _userRepository.UpdateUserAsync(user);

        return new AuthResponse
        {
            Success = true,
            UserId = user.UserId,
            Email = user.Email,
            UserName= user.Username,
            Identity = scopes,
            Message = "Autenticación exitosa",
            AccessToken = accessToken,
            RefreshToken = opaqueRefreshToken
        };
    }
}