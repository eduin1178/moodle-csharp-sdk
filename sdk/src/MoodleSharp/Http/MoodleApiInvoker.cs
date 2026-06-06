using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using MoodleSharp.Configuration;

namespace MoodleSharp.Http;

/// <summary>
/// Implementación de <see cref="IMoodleApiInvoker"/> sobre un
/// <see cref="HttpClient"/> tipado. Hace POST con el cuerpo
/// <c>application/x-www-form-urlencoded</c> (el token no viaja en la URL)
/// y traduce los errores de Moodle a <see cref="MoodleApiException"/>.
/// </summary>
internal sealed class MoodleApiInvoker : IMoodleApiInvoker
{
    private readonly HttpClient _http;
    private readonly MoodleOptions _options;

    private static readonly JsonSerializerOptions ResponseSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    public MoodleApiInvoker(HttpClient http, IOptions<MoodleOptions> options)
    {
        _http = http;
        _options = options.Value;
    }

    public async Task<TResponse> CallAsync<TResponse>(
        string function,
        object? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(function);

        // Parámetros fijos del protocolo REST + los específicos de la función.
        var form = new List<KeyValuePair<string, string>>
        {
            new("wstoken", _options.Token),
            new("wsfunction", function),
            new("moodlewsrestformat", "json"),
        };
        form.AddRange(MoodleParameterEncoder.Encode(parameters));

        using var content = new FormUrlEncodedContent(form);
        using var response = await _http.PostAsync(_options.RestEndpoint, content, cancellationToken)
            .ConfigureAwait(false);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        ThrowIfMoodleError(json, function);

        // Una respuesta vacía o "null" para un tipo de valor no anulable es un error de contrato.
        if (string.IsNullOrWhiteSpace(json) || json == "null")
        {
            return default!;
        }

        try
        {
            return JsonSerializer.Deserialize<TResponse>(json, ResponseSerializerOptions)!;
        }
        catch (JsonException ex)
        {
            throw new MoodleApiException(
                $"No se pudo deserializar la respuesta de '{function}' en {typeof(TResponse).Name}: {ex.Message}",
                function: function);
        }
    }

    /// <summary>
    /// Moodle devuelve HTTP 200 con un objeto {exception, errorcode, message, debuginfo}
    /// cuando algo falla. Lo detectamos y lo elevamos como excepción tipada.
    /// </summary>
    private static void ThrowIfMoodleError(string json, string function)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return;
        }

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object ||
                !doc.RootElement.TryGetProperty("exception", out _))
            {
                return;
            }

            var root = doc.RootElement;
            throw new MoodleApiException(
                message: GetString(root, "message") ?? "Error desconocido de Moodle.",
                exceptionType: GetString(root, "exception"),
                errorCode: GetString(root, "errorcode"),
                debugInfo: GetString(root, "debuginfo"),
                function: function);
        }
        catch (JsonException)
        {
            // No era JSON parseable: dejamos que la deserialización posterior reporte el problema.
        }
    }

    private static string? GetString(JsonElement element, string property)
        => element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}
