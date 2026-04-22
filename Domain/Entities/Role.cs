namespace AuthService.Domain.Entities;

public class Role
{
    public Guid IdRole { get; set; }
    public Guid IdApp { get; set; }
    public string Code { get; set; } = null!;
    public string RoleName { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}