namespace AuthService.Infrastructure.IdGeneration;

/// <summary>
/// Implementación de generador de GUIDs
/// Nota: Actualmente usa Guid.NewGuid() estándar
/// Para migrar a GUID V7 real, instalar: dotnet add package Ulid
/// y descomentar la línea: using Ulid;
/// </summary>
public class GuidGenerator : IGuidGenerator
{
    // using Ulid;  // ← Descomentar cuando instales el paquete Ulid

    public Guid GenerateId()
    {
        // Opción 1: GUID estándar (actual)
        return Guid.NewGuid();

        // Opción 2: GUID V7 con Ulid (descomenta cuando instales el paquete)
        // return Ulid.NewUlid().ToGuid();
    }
}