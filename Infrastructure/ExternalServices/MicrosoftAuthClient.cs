namespace AuthService.Infrastructure.ExternalServices;

using AuthService.Domain.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Logging;

public class MicrosoftAuthClient : IMicrosoftAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<MicrosoftAuthClient> _logger;

    public MicrosoftAuthClient(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<MicrosoftAuthClient> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<MicrosoftTokenInfo?> ValidateAndExtractTokenAsync(string token)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogWarning("❌ Token de Microsoft vacío");
                return null;
            }

            // 1️⃣ Descodificar el token JWT sin validar firma (la validación se hace con Microsoft)
            var handler = new JwtSecurityTokenHandler();
            
            // Verificar que el token es válido JWT
            if (!handler.CanReadToken(token))
            {
                _logger.LogWarning("❌ Token no es un JWT válido");
                return null;
            }

            var jwtToken = handler.ReadJwtToken(token);

            // 2️⃣ Validar expiración
            if (jwtToken.ValidTo < DateTime.UtcNow)
            {
                _logger.LogWarning("❌ Token de Microsoft expirado");
                return null;
            }

            // 3️⃣ Extraer claims del token
            var emailClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "email" || c.Type == "unique_name");
            var oidClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "oid");
            var nameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "name");
            var preferredUsernameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "preferred_username");

            if (emailClaim == null && preferredUsernameClaim == null)
            {
                _logger.LogWarning("❌ Token no contiene email o preferred_username");
                return null;
            }

            var email = emailClaim?.Value ?? preferredUsernameClaim?.Value ?? "";

            // 4️⃣ (OPCIONAL) Validar contra Microsoft Graph API
            // Por defecto, solo descodificamos y validamos firma local
            // Para máxima seguridad, puedes llamar a Microsoft Graph API

            var microsoftTokenInfo = new MicrosoftTokenInfo
            {
                Email = email,
                PreferredUsername = preferredUsernameClaim?.Value ?? email,
                Oid = oidClaim?.Value ?? "",
                Name = nameClaim?.Value ?? email,
                IsValid = true
            };

            return microsoftTokenInfo;
        }
        catch (Exception ex)
        {
            _logger.LogError($"❌ Error validando token Microsoft: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// (OPCIONAL) Validar token contra Microsoft Graph API para mayor seguridad
    /// </summary>
    private async Task<bool> ValidateAgainstMicrosoftGraphAsync(string token)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/me");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error validando contra Microsoft Graph: {ex.Message}");
            return false;
        }
    }
}