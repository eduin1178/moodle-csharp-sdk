using System.ComponentModel.DataAnnotations;

namespace MoodleSharp.Configuration;

/// <summary>
/// Opciones de configuración para conectarse a una instancia de Moodle
/// a través de sus Web Services REST.
/// </summary>
public sealed class MoodleOptions
{
    /// <summary>Sección de configuración por convención (appsettings: "Moodle").</summary>
    public const string SectionName = "Moodle";

    /// <summary>
    /// URL base del sitio Moodle, sin el path del endpoint.
    /// Ejemplo: <c>http://localhost:8088</c>.
    /// </summary>
    [Required]
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Token de servicio (wstoken) del servicio externo configurado en Moodle.
    /// Es una credencial de backend; nunca se expone al cliente final.
    /// </summary>
    [Required]
    public string Token { get; set; } = string.Empty;

    /// <summary>Tiempo máximo de espera por petición. Por defecto 30s.</summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>Path del endpoint REST. Rara vez cambia.</summary>
    public string RestEndpoint { get; set; } = "/webservice/rest/server.php";
}
