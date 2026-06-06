namespace MoodleSharp.Features.Users;

/// <summary>Usuario de Moodle (subconjunto común de campos).</summary>
public sealed class MoodleUser
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Suspended { get; set; }
    public bool Confirmed { get; set; }
}
