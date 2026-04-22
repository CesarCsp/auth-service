namespace AuthService.Domain.Repositories;

using AuthService.Application.DTOs;
using AuthService.Domain.Entities;

public interface IUserRepository
{
    Task<User?> GetUserByUserIdAsync(string userId);
    Task<User?> GetUserByIdAsync(Guid id);
    Task<User?> GetUserByEmailAsync(string email);
    Task AddUserAsync(User user);
    Task UpdateUserAsync(User user);
    Task<User?> GetUserByUsernameAsync(string username);

    Task<bool> UserExistsAsync(Guid id);
    
    /// <summary>
    /// ✅ NUEVO: Obtiene usuario + identidad completa en UNA SOLA QUERY
    /// Optimizado específicamente para RefreshTokenUseCase
    /// </summary>
    Task<UserWithIdentityDto?> GetUserWithIdentityAsync(Guid userId);
    Task<UserWithIdentityDto?> GetUserWithIdentityByEmailAsync(string email);

}