namespace AuthService.Domain.Entities;

public class UserAppRole
{
    public Guid IdUserAppRole { get; set; }
    public Guid IdUser { get; set; }
    public Guid IdApp { get; set; }
    public Guid IdRole { get; set; }
    public bool IsActive { get; set; }
    public DateTime AssignedAt { get; set; }
}