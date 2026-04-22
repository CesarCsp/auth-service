namespace AuthService.Domain.Entities;

public class User
{
    public Guid Id { get; set; }  // ← Cambiar de int a Guid
    public string UserId { get; set; } = null!;
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLogin { get; set; }

    // Validaciones internas de dominio (lógica de negocio)
    public bool IsValidForLogin()
    {
        return Active && !string.IsNullOrWhiteSpace(PasswordHash);
    }

    public void UpdateLastLogin()
    {
        LastLogin = DateTime.UtcNow;
    }
}