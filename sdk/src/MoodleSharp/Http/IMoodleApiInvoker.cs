namespace MoodleSharp.Http;

/// <summary>
/// Punto único de invocación de los Web Services REST de Moodle.
/// Toda función nueva se consume a través de aquí: basta un modelo de
/// respuesta y los parámetros; no hay que tocar la plomería HTTP.
/// </summary>
public interface IMoodleApiInvoker
{
    /// <summary>
    /// Invoca una función de web service y deserializa la respuesta en
    /// <typeparamref name="TResponse"/>.
    /// </summary>
    /// <typeparam name="TResponse">Forma esperada de la respuesta exitosa.</typeparam>
    /// <param name="function">Nombre de la función Moodle (ej. <c>core_user_get_users_by_field</c>).</param>
    /// <param name="parameters">Parámetros (objeto anónimo, DTO o diccionario). Se aplanan al formato Moodle.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <exception cref="MoodleApiException">Si Moodle devuelve un error de negocio.</exception>
    Task<TResponse> CallAsync<TResponse>(
        string function,
        object? parameters = null,
        CancellationToken cancellationToken = default);
}
