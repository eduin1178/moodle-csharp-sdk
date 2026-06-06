namespace MoodleSharp.Features.Enrolments;

/// <summary>Curso en el que un usuario está matriculado.</summary>
public sealed class MoodleEnrolledCourse
{
    public long Id { get; set; }
    public string ShortName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public long Category { get; set; }
    public bool Hidden { get; set; }
}
