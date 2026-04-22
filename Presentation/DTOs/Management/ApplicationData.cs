namespace AuthService.Presentation.DTOs.Management;

/// <summary>
/// Datos de la aplicación creada
/// </summary>
public class ApplicationData
{
    public string AppName { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string Version { get; set; } = default!;
}