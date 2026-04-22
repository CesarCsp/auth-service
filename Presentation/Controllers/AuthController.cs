namespace AuthService.Presentation.Controllers;

using AuthService.Application.DTOs;
using AuthService.Application.UseCases;
using AuthService.Presentation.DTOs.Auth;
using AuthService.Presentation.Responses;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ILoginWithPasswordUseCase _loginUseCase;
    private readonly IRefreshTokenUseCase _refreshTokenUseCase;
    private readonly ILoginWithMicrosoftUseCase _loginWithMicrosoftUseCase;
    private readonly ILogoutUseCase _logoutUseCase;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        ILoginWithPasswordUseCase loginUseCase,
        IRefreshTokenUseCase refreshTokenUseCase,
        ILoginWithMicrosoftUseCase loginWithMicrosoftUseCase,
        ILogoutUseCase logoutUseCase,
        IConfiguration configuration,
        ILogger<AuthController> logger)
    {
        _loginUseCase = loginUseCase;
        _refreshTokenUseCase = refreshTokenUseCase;
        _loginWithMicrosoftUseCase = loginWithMicrosoftUseCase;
        _logoutUseCase = logoutUseCase;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// 🔐 Login con usuario y contraseña
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginData>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<LoginData>>> Login([FromBody] LoginRequest request)
    {
        var result = await _loginUseCase.ExecuteAsync(request);

        SetSecureCookies(result.AccessToken!, result.RefreshToken!);

        var data = BuildLoginData(result);

        return Ok(ApiResponse<LoginData>.Ok(data, "Autenticación exitosa"));
    }

    /// <summary>
    /// 🔐 Login con Microsoft
    /// </summary>
    [HttpPost("login-microsoft")]
    [ProducesResponseType(typeof(ApiResponse<LoginData>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<LoginData>>> LoginWithMicrosoft()
    {
        var authHeader = Request.Headers["Authorization"].ToString();

        if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            return BadRequest(ApiResponse<LoginData>.Fail(
                "Header Authorization es requerido en formato: Bearer <token>",
                "INVALID_HEADER"));
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();

        if (string.IsNullOrWhiteSpace(token))
        {
            return BadRequest(ApiResponse<LoginData>.Fail("Token vacío", "EMPTY_TOKEN"));
        }

        var result = await _loginWithMicrosoftUseCase.ExecuteAsync(token);

        SetSecureCookies(result.AccessToken!, result.RefreshToken!);

        var data = BuildLoginData(result);

        return Ok(ApiResponse<LoginData>.Ok(data, "Autenticación con Microsoft exitosa"));
    }

    /// <summary>
    /// 🔄 Refrescar tokens
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<LoginData>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<LoginData>>> RefreshToken()
    {
        var refreshToken = ExtractRefreshToken();

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return BadRequest(ApiResponse<LoginData>.Fail(
                "Refresh token requerido",
                "REFRESH_TOKEN_REQUIRED"));
        }

        var result = await _refreshTokenUseCase.ExecuteAsync(refreshToken);

        SetSecureCookies(result.AccessToken!, result.RefreshToken!);

        var data = BuildLoginData(result);

        return Ok(ApiResponse<LoginData>.Ok(data, "Token refrescado exitosamente"));
    }

    /// <summary>
    /// 🚪 Logout
    /// </summary>
    [HttpPost("logout")]
    [ProducesResponseType(typeof(ApiResponse<LogoutData>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<LogoutData>>> Logout()
    {
        var refreshToken = ExtractRefreshToken();
        var result = await _logoutUseCase.ExecuteAsync(refreshToken);

        DeleteAuthCookies();

        var data = new LogoutData
        {
            TokenInvalidated = result.TokenInvalidated
        };

        return Ok(ApiResponse<LogoutData>.Ok(data, "Logout exitoso"));
    }

    #region Private Methods

    /// <summary>
    /// ✅ Método privado genérico para construir LoginData
    /// Evita duplicación en Login, LoginWithMicrosoft y RefreshToken
    /// </summary>
    private static LoginData BuildLoginData(AuthResponse result)
    {
        return new LoginData
        {
            UserId = result.UserId!,
            Email = result.Email!,
            UserName = result.UserName!,
            Applications = MapIdentity(result.Identity)?.Applications ?? new List<AppInfo>()
        };
    }

    private string? ExtractRefreshToken()
    {
        var authHeader = Request.Headers["Authorization"].ToString();
        if (!string.IsNullOrWhiteSpace(authHeader) && authHeader.StartsWith("Bearer "))
        {
            return authHeader.Substring("Bearer ".Length).Trim();
        }

        var cookieName = _configuration["CookieSettings:RefreshTokenCookieName"] ?? "refresh_token";
        if (Request.Cookies.TryGetValue(cookieName, out var cookieValue))
        {
            return cookieValue;
        }

        return null;
    }

    private void DeleteAuthCookies()
    {
        var cookieSettings = _configuration.GetSection("CookieSettings");
        var accessTokenCookieName = cookieSettings["AccessTokenCookieName"] ?? "access_token";
        var refreshTokenCookieName = cookieSettings["RefreshTokenCookieName"] ?? "refresh_token";

        var cookieOptions = new CookieOptions
        {
            HttpOnly = cookieSettings.GetValue<bool>("HttpOnly", true),
            Secure = cookieSettings.GetValue<bool>("Secure", true),
            SameSite = Enum.Parse<SameSiteMode>(cookieSettings["SameSite"] ?? "Strict"),
            Expires = DateTimeOffset.UtcNow.AddDays(-1)
        };

        Response.Cookies.Delete(accessTokenCookieName, cookieOptions);
        Response.Cookies.Delete(refreshTokenCookieName, cookieOptions);
    }

    private void SetSecureCookies(string accessToken, string refreshToken)
    {
        var cookieSettings = _configuration.GetSection("CookieSettings");

        var commonCookieOptions = new CookieOptions
        {
            HttpOnly = cookieSettings.GetValue<bool>("HttpOnly", true),
            Secure = cookieSettings.GetValue<bool>("Secure", true),
            SameSite = Enum.Parse<SameSiteMode>(cookieSettings["SameSite"] ?? "Strict")
        };

        var accessTokenCookieName = cookieSettings["AccessTokenCookieName"] ?? "access_token";
        var refreshTokenCookieName = cookieSettings["RefreshTokenCookieName"] ?? "refresh_token";

        var accessTokenCookieOptions = new CookieOptions(commonCookieOptions)
        {
            Expires = DateTimeOffset.UtcNow.AddMinutes(
                cookieSettings.GetValue<int>("AccessTokenCookieExpireMinutes", 30))
        };
        Response.Cookies.Append(accessTokenCookieName, accessToken, accessTokenCookieOptions);

        var refreshTokenCookieOptions = new CookieOptions(commonCookieOptions)
        {
            Expires = DateTimeOffset.UtcNow.AddDays(
                cookieSettings.GetValue<int>("RefreshTokenCookieExpireDays", 1))
        };
        Response.Cookies.Append(refreshTokenCookieName, refreshToken, refreshTokenCookieOptions);
    }

    /// <summary>
    /// Mapea la identidad de Application a Presentation
    /// </summary>
    private static IdentityInfo? MapIdentity(UserIdentityResponse? identity)
    {
        if (identity == null) return null;

        return new IdentityInfo
        {
            Applications = identity.Applications?.Select(app => new AppInfo
            {
                Name = app.AppName,
                Roles = app.Roles?.Select(role => new RoleInfo
                {
                    Name = role.RoleName,
                    Permissions = role.Permissions?.Select(p => p.PermissionName).ToList() ?? new List<string>()
                }).ToList() ?? new List<RoleInfo>()
            }).ToList() ?? new List<AppInfo>()
        };
    }

    #endregion
}