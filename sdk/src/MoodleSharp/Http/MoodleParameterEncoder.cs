using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MoodleSharp.Http;

/// <summary>
/// Convierte un objeto .NET (anónimo, DTO o diccionario) al formato de
/// parámetros que esperan los Web Services de Moodle, que aplanan estructuras
/// anidadas con notación de corchetes. Ejemplos:
/// <code>
/// new { field = "email", values = new[] { "a@x.com", "b@x.com" } }
///   => field=email, values[0]=a@x.com, values[1]=b@x.com
///
/// new { criteria = new[] { new { key = "email", value = "%" } } }
///   => criteria[0][key]=email, criteria[0][value]=%
/// </code>
/// Estrategia: se serializa a <see cref="JsonNode"/> y se recorre el árbol,
/// así soporta cualquier forma sin reflexión manual y sin acoplarse a tipos.
/// </summary>
public static class MoodleParameterEncoder
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>
    /// Aplana <paramref name="parameters"/> a pares clave/valor en formato Moodle.
    /// Devuelve una lista vacía si es <c>null</c>.
    /// </summary>
    public static IReadOnlyList<KeyValuePair<string, string>> Encode(object? parameters)
    {
        var result = new List<KeyValuePair<string, string>>();
        if (parameters is null)
        {
            return result;
        }

        var node = JsonSerializer.SerializeToNode(parameters, parameters.GetType(), SerializerOptions);
        Flatten(prefix: null, node, result);
        return result;
    }

    private static void Flatten(string? prefix, JsonNode? node, List<KeyValuePair<string, string>> sink)
    {
        switch (node)
        {
            case null:
                return;

            case JsonObject obj:
                foreach (var (key, child) in obj)
                {
                    var name = prefix is null ? key : $"{prefix}[{key}]";
                    Flatten(name, child, sink);
                }
                break;

            case JsonArray array:
                for (var i = 0; i < array.Count; i++)
                {
                    var name = prefix is null ? i.ToString(CultureInfo.InvariantCulture) : $"{prefix}[{i}]";
                    Flatten(name, array[i], sink);
                }
                break;

            case JsonValue value:
                if (prefix is null)
                {
                    return; // un valor escalar suelto no es un parámetro válido para Moodle
                }
                sink.Add(new KeyValuePair<string, string>(prefix, Stringify(value)));
                break;
        }
    }

    private static string Stringify(JsonValue value)
    {
        // Moodle espera booleanos como 1/0 y números en formato invariante.
        if (value.TryGetValue<bool>(out var b))
        {
            return b ? "1" : "0";
        }

        if (value.TryGetValue<long>(out var l))
        {
            return l.ToString(CultureInfo.InvariantCulture);
        }

        if (value.TryGetValue<double>(out var d))
        {
            return d.ToString(CultureInfo.InvariantCulture);
        }

        return value.ToString();
    }
}
