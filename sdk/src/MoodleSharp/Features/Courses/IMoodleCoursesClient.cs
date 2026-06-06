namespace MoodleSharp.Features.Courses;

/// <summary>Operaciones de lectura sobre el contenido de cursos.</summary>
public interface IMoodleCoursesClient
{
    /// <summary>
    /// Devuelve las secciones y actividades de un curso.
    /// Función Moodle: <c>core_course_get_contents</c>.
    /// </summary>
    Task<IReadOnlyList<MoodleCourseSection>> GetContentsAsync(
        long courseId,
        CancellationToken cancellationToken = default);
}
