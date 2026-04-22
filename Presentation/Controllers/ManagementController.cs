namespace AuthService.Presentation.Controllers;

using AuthService.Application.UseCases;
using AuthService.Application.DTOs;
using AuthService.Presentation.DTOs.Management;
using AuthService.Presentation.Responses;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// 📋 Controlador de Gestión
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ManagementController : ControllerBase
{
    private readonly ICreateUserUseCase _createUserUseCase;
    private readonly ICreateApplicationUseCase _createApplicationUseCase;
    private readonly ICreateRoleUseCase _createRoleUseCase;
    private readonly IAssignUserRoleUseCase _assignUserRoleUseCase;
    private readonly ILogger<ManagementController> _logger;

    public ManagementController(
        ICreateUserUseCase createUserUseCase,
        ICreateApplicationUseCase createApplicationUseCase,
        ICreateRoleUseCase createRoleUseCase,
        IAssignUserRoleUseCase assignUserRoleUseCase,
        ILogger<ManagementController> logger)
    {
        _createUserUseCase = createUserUseCase;
        _createApplicationUseCase = createApplicationUseCase;
        _createRoleUseCase = createRoleUseCase;
        _assignUserRoleUseCase = assignUserRoleUseCase;
        _logger = logger;
    }

    /// <summary>
    /// 👤 Crear un nuevo usuario
    /// </summary>
    [HttpPost("create-user")]
    [ProducesResponseType(typeof(ApiResponse<UserData>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<UserData>>> CreateUser([FromBody] CreateUserRequest request)
    {
        var result = await _createUserUseCase.ExecuteAsync(request);

        if (!result.Success)
        {
            return StatusCode(result.ErrorCode ?? 500, 
                ApiResponse<UserData>.Fail(result.Message, result.ErrorCode?.ToString() ?? "ERROR"));
        }

        var data = new UserData
        {
            UserId = result.UserId!,
            Username = result.Username!,
            Email = result.Email!
        };

        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<UserData>.Ok(data, "Usuario creado exitosamente"));
    }

    /// <summary>
    /// 📱 Crear una nueva aplicación
    /// </summary>
    [HttpPost("applications")]
    [ProducesResponseType(typeof(ApiResponse<ApplicationData>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ApplicationData>>> CreateApplication([FromBody] CreateApplicationRequest request)
    {
        var result = await _createApplicationUseCase.ExecuteAsync(request);

        var data = new ApplicationData
        {
            AppName = result.AppName!,
            Code = request.Code,
            Version = result.Version!
        };

        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<ApplicationData>.Ok(data, "Aplicación creada exitosamente"));
    }

    /// <summary>
    /// 👮 Crear un nuevo rol
    /// </summary>
    [HttpPost("roles")]
    [ProducesResponseType(typeof(ApiResponse<RoleData>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<RoleData>>> CreateRole([FromBody] CreateRoleRequest request)
    {
        var result = await _createRoleUseCase.ExecuteAsync(request);

        var data = new RoleData
        {
            RoleName = result.RoleName!,
            Code = request.Code,
            IdApp = request.IdApp
        };

        return StatusCode(StatusCodes.Status201Created,
            ApiResponse<RoleData>.Ok(data, "Rol creado exitosamente"));
    }

    /// <summary>
    /// 🔗 Asignar rol a usuario
    /// </summary>
    [HttpPost("users/assign-role")]
    [ProducesResponseType(typeof(ApiResponse<AssignRoleData>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<AssignRoleData>>> AssignUserRole([FromBody] AssignUserRoleRequest request)
    {
        await _assignUserRoleUseCase.ExecuteAsync(request);

        var data = new AssignRoleData
        {
            IdUser = request.IdUser,
            IdApp = request.IdApp,
            IdRole = request.IdRole
        };

        return Ok(ApiResponse<AssignRoleData>.Ok(data, "Rol asignado exitosamente"));
    }
}