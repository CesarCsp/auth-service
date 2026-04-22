namespace AuthService.Application.DTOs;

public class CreateApplicationResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public int? ErrorCode { get; set; }

    public string? AppName { get; set; }
    public string? Version { get; set; }
}