namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;

public interface IAssignUserRoleUseCase
{
    Task<AssignUserRoleResponse> ExecuteAsync(AssignUserRoleRequest request);
}