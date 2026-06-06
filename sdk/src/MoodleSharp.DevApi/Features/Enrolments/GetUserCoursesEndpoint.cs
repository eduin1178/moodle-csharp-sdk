using FastEndpoints;
using MoodleSharp;
using MoodleSharp.Features.Enrolments;

namespace MoodleSharp.DevApi.Features.Enrolments;

/// <summary>Lista los cursos en los que está matriculado un usuario de Moodle.</summary>
public sealed class GetUserCoursesEndpoint(IMoodleClient moodle)
    : EndpointWithoutRequest<IReadOnlyList<MoodleEnrolledCourse>>
{
    public override void Configure()
    {
        Get("/moodle/users/{userId}/courses");
        AllowAnonymous();
        Summary(s => s.Summary = "Cursos de un usuario (matrículas).");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var userId = Route<long>("userId");
        var courses = await moodle.Enrolments.GetUserCoursesAsync(userId, ct);
        await Send.OkAsync(courses, ct);
    }
}
