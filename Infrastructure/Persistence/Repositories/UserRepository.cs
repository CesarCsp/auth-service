namespace AuthService.Infrastructure.Persistence.Repositories;

using AuthService.Application.DTOs;
using AuthService.Application.Exceptions;
using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using AuthService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly AuthDbContext _dbContext;

    public UserRepository(AuthDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> GetUserByUserIdAsync(string userId)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == userId);
    }

    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        return await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task AddUserAsync(User user)
    {
        try
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new ExternalServiceException(
                "Error al crear usuario en base de datos",
                ex,
                ErrorCodes.DatabaseError
            );
        }
    }

    public async Task UpdateUserAsync(User user)
    {
        try
        {
            _dbContext.Users.Update(user);
            await _dbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new ExternalServiceException(
                "Error al actualizar usuario en base de datos",
                ex,
                ErrorCodes.DatabaseError
            );
        }
    }

    public async Task<bool> UserExistsAsync(Guid id)
    {
        return await _dbContext.Users.AnyAsync(u => u.Id == id);
    }

    /// <summary>
    /// ✅ OPTIMIZADO: Una sola query que trae usuario + identidad completa
    /// Reduce 2 queries a 1 query única
    /// </summary>
    public async Task<UserWithIdentityDto?> GetUserWithIdentityAsync(Guid userId)
    {
        var data = await (
            from user in _dbContext.Users.AsNoTracking()
            where user.Id == userId

            // 1. LEFT JOIN con UserAppRoles
            join uar in _dbContext.UserAppRoles.AsNoTracking()
                on user.Id equals uar.IdUser into uarGroup
            from uar in uarGroup.DefaultIfEmpty()

                // 2. LEFT JOIN con Applications
            join app in _dbContext.Applications.AsNoTracking()
                on uar.IdApp equals app.IdApp into appGroup
            from app in appGroup.DefaultIfEmpty()

                // 3. LEFT JOIN con Roles (Clave compuesta)
            join role in _dbContext.Roles.AsNoTracking()
                on new { uar.IdRole, uar.IdApp } equals new { role.IdRole, role.IdApp } into roleGroup
            from role in roleGroup.DefaultIfEmpty()

                // 4. LEFT JOIN con Permissions
            join perm in _dbContext.Permissions.AsNoTracking()
                on role.IdRole equals perm.IdRole into permGroup
            from permission in permGroup.DefaultIfEmpty()

            select new
            {
                // Datos del Usuario
                user.Id,
                user.UserId,
                user.Username,
                user.Email,
                user.PasswordHash,
                user.Active,
                user.CreatedAt,
                user.LastLogin,

                // Lógica de Identidad: Solo es válida si existen registros y están activos
                HasValidIdentity = uar != null && uar.IsActive && role != null && role.IsActive,

                AppCode = app != null ? app.Code : null,
                AppName = app != null ? app.AppName : null,
                RoleCode = role != null ? role.Code : null,
                RoleName = role != null ? role.RoleName : null,
                PermissionCode = permission != null ? permission.Code : null,
                PermissionName = permission != null ? permission.PermissionName : null
            }
        ).ToListAsync();

        // Si la lista está vacía, es que el Guid no existe en la tabla Users
        if (!data.Any())
            return null;

        var first = data.First();

        return new UserWithIdentityDto
        {
            Id = first.Id,
            UserId = first.UserId,
            Username = first.Username,
            Email = first.Email,
            PasswordHash = first.PasswordHash,
            Active = first.Active,
            CreatedAt = first.CreatedAt,
            LastLogin = first.LastLogin,

            // Mapeamos la lista filtrando por la bandera de validez
            IdentityData = data
                .Where(x => x.HasValidIdentity)
                .Select(x => new IdentityDataDto
                {
                    AppCode = x.AppCode,
                    AppName = x.AppName,
                    RoleCode = x.RoleCode,
                    RoleName = x.RoleName,
                    PermissionCode = x.PermissionCode,
                    PermissionName = x.PermissionName
                }).ToList()
        };
    }

    public async Task<UserWithIdentityDto?> GetUserWithIdentityByEmailAsync(string email)
    {
        var data = await (
            from user in _dbContext.Users.AsNoTracking()
            where user.Email == email

            // 1. Left Join con UserAppRoles
            join uar in _dbContext.UserAppRoles.AsNoTracking()
                on user.Id equals uar.IdUser into uarGroup
            from uar in uarGroup.DefaultIfEmpty()

                // 2. Left Join con Applications
            join app in _dbContext.Applications.AsNoTracking()
                on uar.IdApp equals app.IdApp into appGroup
            from app in appGroup.DefaultIfEmpty()

                // 3. Left Join con Roles (usando tipo anónimo para la clave compuesta)
            join role in _dbContext.Roles.AsNoTracking()
                on new { uar.IdRole, uar.IdApp } equals new { role.IdRole, role.IdApp } into roleGroup
            from role in roleGroup.DefaultIfEmpty()

                // 4. Left Join con Permissions
            join perm in _dbContext.Permissions.AsNoTracking()
                on role.IdRole equals perm.IdRole into permGroup
            from permission in permGroup.DefaultIfEmpty()

            select new
            {
                // Datos del usuario (Siempre presentes)
                user.Id,
                user.UserId,
                user.Username,
                user.Email,
                user.PasswordHash,
                user.Active,
                user.CreatedAt,
                user.LastLogin,

                // Flags y datos de identidad (Pueden ser nulos)
                // Agregamos comprobación de nulidad para los campos de tablas unidas
                HasValidRole = uar != null && uar.IsActive && role != null && role.IsActive,
                AppCode = app != null ? app.Code : null,
                AppName = app != null ? app.AppName : null,
                RoleCode = role != null ? role.Code : null,
                RoleName = role != null ? role.RoleName : null,
                PermissionCode = permission != null ? permission.Code : null,
                PermissionName = permission != null ? permission.PermissionName : null
            }
        ).ToListAsync();

        if (!data.Any())
            return null;

        var first = data.First();

        return new UserWithIdentityDto
        {
            Id = first.Id,
            UserId = first.UserId,
            Username = first.Username,
            Email = first.Email,
            PasswordHash = first.PasswordHash,
            Active = first.Active,
            CreatedAt = first.CreatedAt,
            LastLogin = first.LastLogin,

            // Solo incluimos en la lista los que realmente tienen roles activos
            IdentityData = data
                .Where(x => x.HasValidRole)
                .Select(x => new IdentityDataDto
                {
                    AppCode = x.AppCode,
                    AppName = x.AppName,
                    RoleCode = x.RoleCode,
                    RoleName = x.RoleName,
                    PermissionCode = x.PermissionCode,
                    PermissionName = x.PermissionName
                }).ToList()
        };
    }
}