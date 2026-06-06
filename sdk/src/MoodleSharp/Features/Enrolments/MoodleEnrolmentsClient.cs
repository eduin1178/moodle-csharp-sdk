using MoodleSharp.Http;

namespace MoodleSharp.Features.Enrolments;

internal sealed class MoodleEnrolmentsClient : IMoodleEnrolmentsClient
{
    private readonly IMoodleApiInvoker _invoker;

    public MoodleEnrolmentsClient(IMoodleApiInvoker invoker) => _invoker = invoker;

    public async Task<IReadOnlyList<MoodleEnrolledCourse>> GetUserCoursesAsync(
        long userId,
        CancellationToken cancellationToken = default)
    {
        var courses = await _invoker
            .CallAsync<List<MoodleEnrolledCourse>>(
                "core_enrol_get_users_courses",
                new { userid = userId },
                cancellationToken)
            .ConfigureAwait(false);

        return courses ?? [];
    }
}
