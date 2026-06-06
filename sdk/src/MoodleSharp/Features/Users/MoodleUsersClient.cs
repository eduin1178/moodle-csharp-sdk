using MoodleSharp.Http;

namespace MoodleSharp.Features.Users;

internal sealed class MoodleUsersClient : IMoodleUsersClient
{
    private readonly IMoodleApiInvoker _invoker;

    public MoodleUsersClient(IMoodleApiInvoker invoker) => _invoker = invoker;

    public async Task<IReadOnlyList<MoodleUser>> GetByFieldAsync(
        UserField field,
        IEnumerable<string> values,
        CancellationToken cancellationToken = default)
    {
        var parameters = new
        {
            field = ToMoodleField(field),
            values = values.ToArray(),
        };

        var users = await _invoker
            .CallAsync<List<MoodleUser>>("core_user_get_users_by_field", parameters, cancellationToken)
            .ConfigureAwait(false);

        return users ?? [];
    }

    public async Task<MoodleUser?> FindByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var users = await GetByFieldAsync(UserField.Email, [email], cancellationToken).ConfigureAwait(false);
        return users.Count > 0 ? users[0] : null;
    }

    public async Task<MoodleUser?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var users = await GetByFieldAsync(UserField.Username, [username], cancellationToken).ConfigureAwait(false);
        return users.Count > 0 ? users[0] : null;
    }

    private static string ToMoodleField(UserField field) => field switch
    {
        UserField.Id => "id",
        UserField.IdNumber => "idnumber",
        UserField.Username => "username",
        UserField.Email => "email",
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, "Campo de usuario no soportado."),
    };
}
