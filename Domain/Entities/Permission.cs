namespace AuthService.Domain.Entities;

public class Permission
{
    public Guid IdPermission { get; set; }
    public Guid IdRole { get; set; }
    public string Code { get; set; } = null!;
    public string PermissionName { get; set; } = null!;
}