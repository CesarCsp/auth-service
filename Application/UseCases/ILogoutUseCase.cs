namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;

public interface ILogoutUseCase
{
    /// <summary>
    /// Invalida el refresh token en Redis
    /// </summary>
    /// <param name="refreshToken">Refresh token opaco (sin hashear)</param>
    Task<LogoutResponse> ExecuteAsync(string? refreshToken);
}