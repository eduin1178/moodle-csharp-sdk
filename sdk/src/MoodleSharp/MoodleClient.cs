using MoodleSharp.Features.Courses;
using MoodleSharp.Features.Enrolments;
using MoodleSharp.Features.Grades;
using MoodleSharp.Features.Users;
using MoodleSharp.Http;

namespace MoodleSharp;

internal sealed class MoodleClient : IMoodleClient
{
    public MoodleClient(
        IMoodleUsersClient users,
        IMoodleEnrolmentsClient enrolments,
        IMoodleCoursesClient courses,
        IMoodleGradesClient grades,
        IMoodleApiInvoker api)
    {
        Users = users;
        Enrolments = enrolments;
        Courses = courses;
        Grades = grades;
        Api = api;
    }

    public IMoodleUsersClient Users { get; }
    public IMoodleEnrolmentsClient Enrolments { get; }
    public IMoodleCoursesClient Courses { get; }
    public IMoodleGradesClient Grades { get; }
    public IMoodleApiInvoker Api { get; }
}
