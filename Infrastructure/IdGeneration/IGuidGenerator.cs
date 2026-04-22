namespace AuthService.Infrastructure.IdGeneration;

/// <summary>
/// Generador de identificadores únicos
/// </summary>
public interface IGuidGenerator
{
    /// <summary>
    /// Genera un nuevo GUID (actualmente Guid.NewGuid estándar)
    /// En el futuro puede migrar a GUID V7 si se instala Ulid
    /// </summary>
    Guid GenerateId();
}