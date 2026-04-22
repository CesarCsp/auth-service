namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;

public interface ICreateRoleUseCase
{
    Task<CreateRoleResponse> ExecuteAsync(CreateRoleRequest request);
}