using MoodleSharp.Http;

namespace MoodleSharp.Features.Courses;

internal sealed class MoodleCoursesClient : IMoodleCoursesClient
{
    private readonly IMoodleApiInvoker _invoker;

    public MoodleCoursesClient(IMoodleApiInvoker invoker) => _invoker = invoker;

    public async Task<IReadOnlyList<MoodleCourseSection>> GetContentsAsync(
        long courseId,
        CancellationToken cancellationToken = default)
    {
        var sections = await _invoker
            .CallAsync<List<MoodleCourseSection>>(
                "core_course_get_contents",
                new { courseid = courseId },
                cancellationToken)
            .ConfigureAwait(false);

        return sections ?? [];
    }
}
