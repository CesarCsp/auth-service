namespace AuthService.Application.DTOs;

public class CreateApplicationRequest
{
    /// <summary>
    /// Nombre de la aplicación
    /// </summary>
    public string AppName { get; set; } = null!;

    /// <summary>
    /// Versión de la aplicación (ej: "1.0.0")
    /// </summary>
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// Código único de la aplicación (ej: "APP001")
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// Descripción de la aplicación
    /// </summary>
    public string? Description { get; set; }
}