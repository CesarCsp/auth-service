namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;

public interface ICreateApplicationUseCase
{
    Task<CreateApplicationResponse> ExecuteAsync(CreateApplicationRequest request);
}