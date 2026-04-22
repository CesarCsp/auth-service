namespace AuthService.Application.DTOs;

public class HashPasswordResponse
{
    /// <summary>
    /// Contraseña ingresada (para referencia)
    /// </summary>
    public string Password { get; set; } = null!;

    /// <summary>
    /// Hash generado con BCrypt (costo 12)
    /// </summary>
    public string Hash { get; set; } = null!;

    /// <summary>
    /// Largo del hash (BCrypt siempre retorna 60 caracteres)
    /// </summary>
    public int HashLength { get; set; }

    /// <summary>
    /// SQL UPDATE para guardar en BD
    /// </summary>
    public string SqlUpdate { get; set; } = null!;

    /// <summary>
    /// Mensaje
    /// </summary>
    public string Message { get; set; } = "Hash generado exitosamente";
}