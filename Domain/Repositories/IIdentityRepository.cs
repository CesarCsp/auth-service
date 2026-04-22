namespace AuthService.Domain.Repositories;

using AuthService.Application.DTOs;
using AuthService.Domain.Entities;

public interface IIdentityRepository
{
    /// <summary>
    /// Obtiene todas las aplicaciones, roles y permisos de un usuario
    /// </summary>
    Task<List<IdentityDataDto>> GetUserIdentityDataAsync(Guid userId);

    /// <summary>
    /// Obtiene los roles asignados a un usuario para una aplicación específica
    /// </summary>
    Task<List<(Role Role, List<Permission> Permissions)>> GetUserRolesWithPermissionsAsync(Guid userId, Guid appId);
}