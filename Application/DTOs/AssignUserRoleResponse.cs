namespace AuthService.Application.DTOs;

public class AssignUserRoleResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public int? ErrorCode { get; set; }
}