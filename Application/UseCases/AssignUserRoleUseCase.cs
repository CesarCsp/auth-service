namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;
using AuthService.Application.Exceptions;
using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using AuthService.Infrastructure.Persistence;
using AuthService.Infrastructure.IdGeneration;
using Microsoft.EntityFrameworkCore;

public class AssignUserRoleUseCase : IAssignUserRoleUseCase
{
    private readonly AuthDbContext _dbContext;
    private readonly IUserRepository _userRepository;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ILogger<AssignUserRoleUseCase> _logger;

    public AssignUserRoleUseCase(
        AuthDbContext dbContext,
        IUserRepository userRepository,
        IGuidGenerator guidGenerator,
        ILogger<AssignUserRoleUseCase> logger)
    {
        _dbContext = dbContext;
        _userRepository = userRepository;
        _guidGenerator = guidGenerator;
        _logger = logger;
    }

    public async Task<AssignUserRoleResponse> ExecuteAsync(AssignUserRoleRequest request)
    {
        ValidateRequest(request);

        var user = await _userRepository.GetUserByIdAsync(request.IdUser);
        if (user == null)
        {
            throw new NotFoundException(
                "Usuario no encontrado",
                ErrorCodes.UserNotFound
            );
        }

        var app = await _dbContext.Applications
            .FirstOrDefaultAsync(a => a.IdApp == request.IdApp);

        if (app == null)
        {
            throw new NotFoundException(
                "Aplicación no encontrada",
                ErrorCodes.AppNotFound
            );
        }

        var role = await _dbContext.Roles
            .FirstOrDefaultAsync(r =>
                r.IdRole == request.IdRole && r.IdApp == request.IdApp);

        if (role == null)
        {
            throw new ValidationException(
                "Rol no encontrado o no pertenece a la aplicación",
                ErrorCodes.ValidationError
            );
        }

        var existingAssignment = await _dbContext.UserAppRoles
            .FirstOrDefaultAsync(uar =>
                uar.IdUser == request.IdUser &&
                uar.IdApp == request.IdApp &&
                uar.IdRole == request.IdRole);

        if (existingAssignment != null)
        {
            throw new ValidationException(
                "Usuario ya tiene este rol asignado",
                ErrorCodes.ValidationError
            );
        }

        var userAppRole = new UserAppRole
        {
            IdUserAppRole = _guidGenerator.GenerateId(),
            IdUser = request.IdUser,
            IdApp = request.IdApp,
            IdRole = request.IdRole,
            IsActive = true,
            AssignedAt = DateTime.UtcNow
        };

        _dbContext.UserAppRoles.Add(userAppRole);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            $"✅ Rol asignado - Usuario: {request.IdUser}, App: {request.IdApp}, Rol: {request.IdRole}"
        );

        return new AssignUserRoleResponse
        {
            Success = true,
            Message = "Rol asignado exitosamente"
        };
    }

    private void ValidateRequest(AssignUserRoleRequest request)
    {
        if (request.IdUser == Guid.Empty)
            throw new ValidationException("IdUser es requerido");

        if (request.IdApp == Guid.Empty)
            throw new ValidationException("IdApp es requerido");

        if (request.IdRole == Guid.Empty)
            throw new ValidationException("IdRole es requerido");
    }
}