using MoodleSharp.Http;

namespace MoodleSharp.Features.Grades;

internal sealed class MoodleGradesClient : IMoodleGradesClient
{
    private readonly IMoodleApiInvoker _invoker;

    public MoodleGradesClient(IMoodleApiInvoker invoker) => _invoker = invoker;

    public async Task<MoodleUserGrades?> GetUserGradeItemsAsync(
        long courseId,
        long userId,
        CancellationToken cancellationToken = default)
    {
        var response = await _invoker
            .CallAsync<MoodleGradeItemsResponse>(
                "gradereport_user_get_grade_items",
                new { courseid = courseId, userid = userId },
                cancellationToken)
            .ConfigureAwait(false);

        return response?.UserGrades.FirstOrDefault();
    }
}
