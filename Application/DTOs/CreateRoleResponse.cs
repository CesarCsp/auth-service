namespace AuthService.Application.DTOs;

public class CreateRoleResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public int? ErrorCode { get; set; }

    public string? RoleName { get; set; }
}