namespace MoodleSharp.Http;

/// <summary>
/// Se lanza cuando Moodle devuelve una respuesta de error.
/// Atención: Moodle responde con HTTP 200 incluso ante errores de negocio;
/// el error viaja en el cuerpo JSON (exception/errorcode/message). El SDK
/// lo detecta y lo convierte en esta excepción.
/// </summary>
public sealed class MoodleApiException : Exception
{
    /// <summary>Clase de excepción de Moodle (campo "exception").</summary>
    public string? ExceptionType { get; }

    /// <summary>Código de error de Moodle (campo "errorcode").</summary>
    public string? ErrorCode { get; }

    /// <summary>Información de depuración adicional (campo "debuginfo"), si está disponible.</summary>
    public string? DebugInfo { get; }

    /// <summary>Función de web service que se estaba invocando.</summary>
    public string? Function { get; }

    public MoodleApiException(
        string message,
        string? exceptionType = null,
        string? errorCode = null,
        string? debugInfo = null,
        string? function = null)
        : base(message)
    {
        ExceptionType = exceptionType;
        ErrorCode = errorCode;
        DebugInfo = debugInfo;
        Function = function;
    }
}
