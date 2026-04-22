namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;
using AuthService.Application.Exceptions;
using AuthService.Domain.Entities;
using AuthService.Infrastructure.Persistence;
using AuthService.Infrastructure.IdGeneration;
using Microsoft.EntityFrameworkCore;

public class CreateRoleUseCase : ICreateRoleUseCase
{
    private readonly AuthDbContext _dbContext;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ILogger<CreateRoleUseCase> _logger;

    public CreateRoleUseCase(
        AuthDbContext dbContext,
        IGuidGenerator guidGenerator,
        ILogger<CreateRoleUseCase> logger)
    {
        _dbContext = dbContext;
        _guidGenerator = guidGenerator;
        _logger = logger;
    }

    public async Task<CreateRoleResponse> ExecuteAsync(CreateRoleRequest request)
    {
        ValidateRequest(request);

        var app = await _dbContext.Applications
            .FirstOrDefaultAsync(a => a.IdApp == request.IdApp);

        if (app == null)
        {
            throw new NotFoundException(
                "Aplicación no encontrada",
                ErrorCodes.AppNotFound
            );
        }

        var existingRole = await _dbContext.Roles
            .FirstOrDefaultAsync(r => r.IdApp == request.IdApp && r.Code == request.Code);

        if (existingRole != null)
        {
            throw new ConflictException(
                "Rol con este código ya existe en la aplicación",
                ErrorCodes.RoleAlreadyExists
            );
        }

        var newRole = new Role
        {
            IdRole = _guidGenerator.GenerateId(),
            IdApp = request.IdApp,
            Code = request.Code,
            RoleName = request.RoleName,
            Description = request.Description,
            IsActive = true
        };

        _dbContext.Roles.Add(newRole);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            $"✅ Rol creado - Código: {request.Code}, Nombre: {request.RoleName}, App: {request.IdApp}"
        );

        return new CreateRoleResponse
        {
            Success = true,
            Message = "Rol creado exitosamente",
            RoleName = newRole.RoleName
        };
    }

    private void ValidateRequest(CreateRoleRequest request)
    {
        if (request.IdApp == Guid.Empty)
            throw new ValidationException(
                "IdApp es requerido",
                ErrorCodes.ValidationError
            );

        if (string.IsNullOrWhiteSpace(request.Code))
            throw new ValidationException(
                "Code es requerido",
                ErrorCodes.ValidationError
            );

        if (string.IsNullOrWhiteSpace(request.RoleName))
            throw new ValidationException(
                "RoleName es requerido",
                ErrorCodes.ValidationError
            );
    }
}