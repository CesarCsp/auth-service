namespace AuthService.Domain.Entities;

public class Application
{
    public Guid IdApp { get; set; }
    public string Code { get; set; } = null!;
    public string AppName { get; set; } = null!;
    public string? Description { get; set; }
    public string Version { get; set; } = "1.0.0";
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}