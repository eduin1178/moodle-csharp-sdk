namespace MoodleSharp.Features.Users;

/// <summary>Operaciones de lectura sobre usuarios de Moodle.</summary>
public interface IMoodleUsersClient
{
    /// <summary>
    /// Busca usuarios por un campo. Función Moodle: <c>core_user_get_users_by_field</c>.
    /// </summary>
    /// <param name="field">Campo de búsqueda (id, idnumber, username, email).</param>
    /// <param name="values">Valores a buscar para ese campo.</param>
    Task<IReadOnlyList<MoodleUser>> GetByFieldAsync(
        UserField field,
        IEnumerable<string> values,
        CancellationToken cancellationToken = default);

    /// <summary>Atajo: busca un único usuario por su email. Devuelve <c>null</c> si no existe.</summary>
    Task<MoodleUser?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Atajo: busca un único usuario por su username. Devuelve <c>null</c> si no existe.</summary>
    Task<MoodleUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);
}

/// <summary>Campos admitidos por <c>core_user_get_users_by_field</c>.</summary>
public enum UserField
{
    Id,
    IdNumber,
    Username,
    Email,
}
