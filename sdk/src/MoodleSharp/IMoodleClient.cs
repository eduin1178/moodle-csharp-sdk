using MoodleSharp.Features.Courses;
using MoodleSharp.Features.Enrolments;
using MoodleSharp.Features.Grades;
using MoodleSharp.Features.Users;
using MoodleSharp.Http;

namespace MoodleSharp;

/// <summary>
/// Punto de entrada del SDK. Agrupa las áreas de Moodle por feature.
/// Inyéctalo (o inyecta los clientes por área directamente) vía DI.
/// </summary>
public interface IMoodleClient
{
    /// <summary>Usuarios.</summary>
    IMoodleUsersClient Users { get; }

    /// <summary>Matrículas (cursos de un usuario).</summary>
    IMoodleEnrolmentsClient Enrolments { get; }

    /// <summary>Contenido de cursos.</summary>
    IMoodleCoursesClient Courses { get; }

    /// <summary>Calificaciones.</summary>
    IMoodleGradesClient Grades { get; }

    /// <summary>
    /// Invocador crudo para llamar cualquier función de Moodle aún no envuelta.
    /// Vía de escape para extensiones puntuales sin esperar a una versión del SDK.
    /// </summary>
    IMoodleApiInvoker Api { get; }
}
