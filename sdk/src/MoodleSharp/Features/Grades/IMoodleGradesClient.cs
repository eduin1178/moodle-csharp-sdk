namespace MoodleSharp.Features.Grades;

/// <summary>Operaciones de lectura sobre el libro de calificaciones.</summary>
public interface IMoodleGradesClient
{
    /// <summary>
    /// Obtiene los ítems de calificación de un usuario en un curso, con las notas
    /// ya calculadas por Moodle. Función: <c>gradereport_user_get_grade_items</c>.
    /// </summary>
    /// <param name="courseId">Id del curso.</param>
    /// <param name="userId">Id del usuario.</param>
    Task<MoodleUserGrades?> GetUserGradeItemsAsync(
        long courseId,
        long userId,
        CancellationToken cancellationToken = default);
}
