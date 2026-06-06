using FastEndpoints;
using MoodleSharp;
using MoodleSharp.Features.Courses;

namespace MoodleSharp.DevApi.Features.Courses;

/// <summary>Lista las secciones y actividades (ejercicios) de un curso.</summary>
public sealed class GetCourseContentsEndpoint(IMoodleClient moodle)
    : EndpointWithoutRequest<IReadOnlyList<MoodleCourseSection>>
{
    public override void Configure()
    {
        Get("/moodle/courses/{courseId}/contents");
        AllowAnonymous();
        Summary(s => s.Summary = "Contenido de un curso: secciones y actividades.");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var courseId = Route<long>("courseId");
        var sections = await moodle.Courses.GetContentsAsync(courseId, ct);
        await Send.OkAsync(sections, ct);
    }
}
