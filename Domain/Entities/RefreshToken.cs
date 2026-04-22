namespace AuthService.Domain.Entities;

/// <summary>
/// ⚠️ DEPRECADO: Ya no se usa esta tabla.
/// Los refresh tokens se almacenan en Redis con hash SHA-256
/// Mantener solo por referencia histórica
/// </summary>
[Obsolete("Use Redis storage instead. This table is no longer used.")]
public class RefreshToken
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public string Token { get; set; } = null!;
    public DateTime ExpiryDate { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime CreatedAt { get; set; }

    public bool IsValid()
    {
        return !IsRevoked && ExpiryDate > DateTime.UtcNow;
    }

    public void Revoke()
    {
        IsRevoked = true;
    }
}