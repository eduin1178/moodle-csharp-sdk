using FastEndpoints;
using MoodleSharp;
using MoodleSharp.Features.Users;

namespace MoodleSharp.DevApi.Features.Users;

/// <summary>Petición para buscar un usuario de Moodle por email o username.</summary>
public sealed class LookupUserRequest
{
    public string? Email { get; set; }
    public string? Username { get; set; }
}

/// <summary>
/// Simula el paso previo a "vincular usuario" en SINAI: dado un email o username,
/// resuelve el usuario de Moodle (de donde SINAI tomaría el id para guardarlo).
/// </summary>
public sealed class LookupUserEndpoint(IMoodleClient moodle)
    : Endpoint<LookupUserRequest, MoodleUser>
{
    public override void Configure()
    {
        Post("/moodle/users/lookup");
        AllowAnonymous();
        Summary(s => s.Summary = "Busca un usuario de Moodle por email o username.");
    }

    public override async Task HandleAsync(LookupUserRequest req, CancellationToken ct)
    {
        MoodleUser? user;

        if (!string.IsNullOrWhiteSpace(req.Email))
        {
            user = await moodle.Users.FindByEmailAsync(req.Email, ct);
        }
        else if (!string.IsNullOrWhiteSpace(req.Username))
        {
            user = await moodle.Users.FindByUsernameAsync(req.Username, ct);
        }
        else
        {
            ThrowError("Debes indicar 'email' o 'username'.");
            return;
        }

        if (user is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(user, ct);
    }
}
