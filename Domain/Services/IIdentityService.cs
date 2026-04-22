namespace AuthService.Domain.Services;

using AuthService.Application.DTOs;
using AuthService.Domain.Entities;

public interface IIdentityService
{
    /// <summary>
    /// Obtiene TODA la información de identidad del usuario en una sola operación:
    /// - Estructura jerárquica (Aplicaciones → Roles → Permisos)
    /// - Lista plana de permisos (para JWT)
    /// </summary>
    Task<UserIdentityData> GetUserIdentityDataAsync(User user);

    /// <summary>
    /// ✅ NUEVO: Procesa datos de identidad ya obtenidos desde BD
    /// Transformamos una lista de IdentityDataDto en estructura jerárquica + scopes JWT
    /// Se usa en RefreshTokenUseCase para evitar una llamada adicional a BD
    /// </summary>
    UserIdentityData ProcessIdentityData(List<IdentityDataDto> identityData);
}