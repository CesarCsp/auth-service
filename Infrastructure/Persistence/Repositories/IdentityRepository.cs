namespace AuthService.Infrastructure.Persistence.Repositories;

using AuthService.Application.DTOs;
using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using AuthService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class IdentityRepository : IIdentityRepository
{
    private readonly AuthDbContext _dbContext;

    public IdentityRepository(AuthDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Obtiene todas las aplicaciones, roles y permisos de un usuario
    /// Incluye roles SIN permisos (usando LEFT JOIN)
    /// </summary>
    public async Task<List<IdentityDataDto>> GetUserIdentityDataAsync(Guid userId)
    {
        return await(
            from uar in _dbContext.UserAppRoles.AsNoTracking()

            join app in _dbContext.Applications.AsNoTracking()
                on uar.IdApp equals app.IdApp

            join role in _dbContext.Roles.AsNoTracking()
                on new { uar.IdRole, uar.IdApp } equals new { role.IdRole, role.IdApp }

            join perm in _dbContext.Permissions.AsNoTracking()
                on role.IdRole equals perm.IdRole into permGroup

            from permission in permGroup.DefaultIfEmpty()

            where uar.IdUser == userId
                  && uar.IsActive
                  && role.IsActive

            select new IdentityDataDto
            {
                AppCode = app.Code,
                AppName = app.AppName,

                RoleCode = role.Code,
                RoleName = role.RoleName,

                PermissionCode = permission != null ? permission.Code : null,
                PermissionName = permission != null ? permission.PermissionName : null
            }
        ).ToListAsync();

    }
    public async Task<List<(Role Role, List<Permission> Permissions)>> GetUserRolesWithPermissionsAsync(Guid userId, Guid appId)
    {
        var roles = await _dbContext.UserAppRoles
            .Where(uar => uar.IdUser == userId && uar.IdApp == appId && uar.IsActive)
            .Join(_dbContext.Roles,
                uar => uar.IdRole,
                role => role.IdRole,
                (uar, role) => role)
            .Where(role => role.IsActive)
            .Distinct()
            .ToListAsync();

        var result = new List<(Role, List<Permission>)>();

        foreach (var role in roles)
        {
            var permissions = await _dbContext.Permissions
                .Where(p => p.IdRole == role.IdRole)
                .ToListAsync();

            result.Add((role, permissions));
        }

        return result;
    }
}