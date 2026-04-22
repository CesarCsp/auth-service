namespace AuthService.Infrastructure.Security;

using AuthService.Application.DTOs;
using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using AuthService.Domain.Services;
using Microsoft.Extensions.Logging;

public class IdentityService : IIdentityService
{
    private readonly IIdentityRepository _identityRepository;
    private readonly ILogger<IdentityService> _logger;

    public IdentityService(
        IIdentityRepository identityRepository,
        ILogger<IdentityService> logger)
    {
        _identityRepository = identityRepository;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene TODA la identidad del usuario en UNA SOLA llamada a BD
    /// </summary>
    public async Task<UserIdentityData> GetUserIdentityDataAsync(User user)
    {
        _logger.LogInformation($"🔍 Obteniendo identidad completa del usuario: {user.UserId}");

        var identityData = await _identityRepository.GetUserIdentityDataAsync(user.Id);

        if (!identityData.Any())
        {
            _logger.LogWarning("⚠️ Usuario sin datos de identidad");

            return new UserIdentityData
            {
                scopes = new UserIdentityResponse { Applications = new() },
                scopesJwt = new()
            };
        }

        _logger.LogInformation($"✅ Datos obtenidos: {identityData.Count} registros");

        var scopes = ExtractScopes(identityData);
        var scopesJwt = ExtractScopesForJwt(identityData);

        return new UserIdentityData
        {
            scopes = scopes,
            scopesJwt = scopesJwt
        };
    }

    /// <summary>
    /// ✅ NUEVO: Procesa datos de identidad para retornar estructura completa + scopes JWT
    /// </summary>
    public UserIdentityData ProcessIdentityData(List<IdentityDataDto> identityData)
    {
        if (!identityData.Any())
        {
            return new UserIdentityData
            {
                scopes = new UserIdentityResponse { Applications = new() },
                scopesJwt = new()
            };
        }

        var scopes = ExtractScopes(identityData);
        var scopesJwt = ExtractScopesForJwt(identityData);

        return new UserIdentityData
        {
            scopes = scopes,
            scopesJwt = scopesJwt
        };
    }

    /// <summary>
    /// RESPONSABILIDAD 1: Construir estructura jerárquica JSON
    /// </summary>
    private UserIdentityResponse ExtractScopes(List<IdentityDataDto> data)
    {
        var groupedByApp = data
            .GroupBy(x => new { x.AppCode, x.AppName })
            .Select(appGroup => new ApplicationIdentity
            {
                AppName = appGroup.Key.AppName,
                Roles = appGroup
                    .GroupBy(x => new { x.RoleCode, x.RoleName })
                    .Select(roleGroup => new RoleIdentity
                    {
                        RoleName = roleGroup.Key.RoleName,
                        Permissions = roleGroup
                            .Where(x => x.PermissionName != null)
                            .Select(x => new PermissionIdentity
                            {
                                PermissionName = x.PermissionName!
                            })
                            .DistinctBy(x => x.PermissionName)
                            .ToList()
                    })
                    .ToList()
            })
            .ToList();

        return new UserIdentityResponse
        {
            Applications = groupedByApp
        };
    }

    /// <summary>
    /// RESPONSABILIDAD 2: Extraer permisos planos para JWT
    /// </summary>
    private List<string> ExtractScopesForJwt(List<IdentityDataDto> data)
    {
        return data
            .Select(x =>
                x.PermissionName != null
                    ? $"{x.AppName}|{x.RoleName}|{x.PermissionName}"
                    : $"{x.AppName}|{x.RoleName}"
            )
            .Distinct()
            .OrderBy(x => x)
            .ToList();
    }
}