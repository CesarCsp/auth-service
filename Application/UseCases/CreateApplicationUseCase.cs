namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;
using AuthService.Application.Exceptions;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Persistence;
using AuthService.Infrastructure.IdGeneration;
using Microsoft.EntityFrameworkCore;

public class CreateApplicationUseCase : ICreateApplicationUseCase
{
    private readonly AuthDbContext _dbContext;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ILogger<CreateApplicationUseCase> _logger;

    public CreateApplicationUseCase(
        AuthDbContext dbContext,
        IGuidGenerator guidGenerator,
        ILogger<CreateApplicationUseCase> logger)
    {
        _dbContext = dbContext;
        _guidGenerator = guidGenerator;
        _logger = logger;
    }

    public async Task<CreateApplicationResponse> ExecuteAsync(CreateApplicationRequest request)
    {
        ValidateRequest(request);

        var existingApp = await _dbContext.Applications
            .FirstOrDefaultAsync(a => a.Code == request.Code);

        if (existingApp != null)
        {
            throw new ConflictException(
                "Aplicación con este código ya existe",
                ErrorCodes.ApplicationAlreadyExists
            );
        }

        var newApp = new Application
        {
            IdApp = _guidGenerator.GenerateId(),
            Code = request.Code,
            AppName = request.AppName,
            Description = request.Description,
            Version = request.Version,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.Applications.Add(newApp);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            $"✅ Aplicación creada - Código: {request.Code}, Nombre: {request.AppName}"
        );

        return new CreateApplicationResponse
        {
            Success = true,
            Message = "Aplicación creada exitosamente",
            AppName = newApp.AppName,
            Version = newApp.Version
        };
    }

    private void ValidateRequest(CreateApplicationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.AppName))
            throw new ValidationException(
                "AppName es requerido",
                ErrorCodes.ValidationError
            );

        if (string.IsNullOrWhiteSpace(request.Code))
            throw new ValidationException(
                "Code es requerido",
                ErrorCodes.ValidationError
            );

        if (string.IsNullOrWhiteSpace(request.Version))
            throw new ValidationException(
                "Version es requerido",
                ErrorCodes.ValidationError
            );
    }
}