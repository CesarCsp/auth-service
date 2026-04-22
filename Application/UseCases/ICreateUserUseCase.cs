namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;

public interface ICreateUserUseCase
{
    Task<CreateUserResponse> ExecuteAsync(CreateUserRequest request);
}