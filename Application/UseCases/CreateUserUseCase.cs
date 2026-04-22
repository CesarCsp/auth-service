namespace AuthService.Application.UseCases;

using AuthService.Application.DTOs;
using AuthService.Application.Exceptions;
using AuthService.Domain.Entities;
using AuthService.Domain.Repositories;
using AuthService.Infrastructure.Security;
using AuthService.Infrastructure.IdGeneration;
using Microsoft.Extensions.Logging;

public class CreateUserUseCase : ICreateUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IHashService _hashService;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ILogger<CreateUserUseCase> _logger;

    public CreateUserUseCase(
        IUserRepository userRepository,
        IHashService hashService,
        IGuidGenerator guidGenerator,
        ILogger<CreateUserUseCase> logger)
    {
        _userRepository = userRepository;
        _hashService = hashService;
        _guidGenerator = guidGenerator;
        _logger = logger;
    }

    public async Task<CreateUserResponse> ExecuteAsync(CreateUserRequest request)
    {
        
            // 1️⃣ Validar entrada
            ValidateRequest(request);

            // 2️⃣ Verificar que UserId no existe
            var existingUserByUserId = await _userRepository.GetUserByUserIdAsync(request.UserId);
            if (existingUserByUserId != null)
            {
                _logger.LogWarning($"❌ Usuario con UserId '{request.UserId}' ya existe");
                return new CreateUserResponse
                {
                    Success = false,
                    Message = "Usuario con este UserId ya existe",
                    ErrorCode = 409
                };
            }

            // 3️⃣ Verificar que Email no existe
            var existingUserByEmail = await _userRepository.GetUserByEmailAsync(request.Email);
            if (existingUserByEmail != null)
            {
                _logger.LogWarning($"❌ Usuario con Email '{request.Email}' ya existe");
                return new CreateUserResponse
                {
                    Success = false,
                    Message = "Usuario con este Email ya existe",
                    ErrorCode = 409
                };
            }

            // 4️⃣ Verificar que Username no existe
            var existingUserByUsername = await _userRepository.GetUserByUsernameAsync(request.Username);
            if (existingUserByUsername != null)
            {
                _logger.LogWarning($"❌ Usuario con Username '{request.Username}' ya existe");
                return new CreateUserResponse
                {
                    Success = false,
                    Message = "Usuario con este Username ya existe",
                    ErrorCode = 409
                };
            }

            // 5️⃣ Hashear contraseña con BCrypt
            var passwordHash = _hashService.HashPassword(request.Password);

            // 6️⃣ Crear nuevo usuario
            var newUser = new User
            {
                Id = _guidGenerator.GenerateId(),
                UserId = request.UserId,
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                Active = true,
                CreatedAt = DateTime.UtcNow,
                LastLogin = null
            };

            // 7️⃣ Guardar en base de datos
            await _userRepository.AddUserAsync(newUser);

            _logger.LogInformation($"✅ Usuario creado exitosamente - UserId: {request.UserId}, Username: {request.Username}, Email: {request.Email}");

            return new CreateUserResponse
            {
                Success = true,
                Message = "Usuario creado exitosamente",
                UserId = newUser.UserId,
                Username = newUser.Username,
                Email = newUser.Email
            };
        
     
    }

    private void ValidateRequest(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
            throw new ValidationException("UserId es requerido", "INVALID_USER_ID");

        if (string.IsNullOrWhiteSpace(request.Username))
            throw new ValidationException("Username es requerido", "INVALID_USERNAME");

        if (request.Username.Length < 3 || request.Username.Length > 100)
            throw new ValidationException("Username debe tener entre 3 y 100 caracteres", "INVALID_USERNAME_LENGTH");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ValidationException("Email es requerido", "INVALID_EMAIL");

        if (!IsValidEmail(request.Email))
            throw new ValidationException("Email inválido", "INVALID_EMAIL_FORMAT");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new ValidationException("Password es requerido", "INVALID_PASSWORD");

    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}