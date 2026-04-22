namespace AuthService.Application.DTOs;

/// <summary>
/// DTO que contiene el usuario y su identidad completa en una sola consulta
/// Evita 2 llamadas a BD (GetUserByIdAsync + GetUserIdentityDataAsync)
/// </summary>
public class UserWithIdentityDto
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = null!;
    public string Username { get; set; } = null!;  // ← NUEVO
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLogin { get; set; }

    // Datos de identidad (para estructurar en el servicio)
    public List<IdentityDataDto> IdentityData { get; set; } = new();
}