namespace MoodleSharp.Features.Enrolments;

/// <summary>Operaciones de lectura sobre matrículas.</summary>
public interface IMoodleEnrolmentsClient
{
    /// <summary>
    /// Lista los cursos donde el usuario está matriculado.
    /// Función Moodle: <c>core_enrol_get_users_courses</c>.
    /// </summary>
    Task<IReadOnlyList<MoodleEnrolledCourse>> GetUserCoursesAsync(
        long userId,
        CancellationToken cancellationToken = default);
}
