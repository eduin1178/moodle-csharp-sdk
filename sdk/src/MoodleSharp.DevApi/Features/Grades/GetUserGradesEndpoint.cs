using FastEndpoints;
using MoodleSharp;
using MoodleSharp.Features.Grades;

namespace MoodleSharp.DevApi.Features.Grades;

/// <summary>
/// Simula el paso "importar calificaciones": trae los ítems de calificación
/// (con la nota ya calculada por Moodle) de un usuario en un curso.
/// </summary>
public sealed class GetUserGradesEndpoint(IMoodleClient moodle)
    : EndpointWithoutRequest<MoodleUserGrades>
{
    public override void Configure()
    {
        Get("/moodle/courses/{courseId}/users/{userId}/grades");
        AllowAnonymous();
        Summary(s => s.Summary = "Calificaciones de un usuario en un curso (notas formateadas por Moodle).");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var courseId = Route<long>("courseId");
        var userId = Route<long>("userId");

        var grades = await moodle.Grades.GetUserGradeItemsAsync(courseId, userId, ct);

        if (grades is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(grades, ct);
    }
}
