namespace MoodleSharp.Features.Grades;

/// <summary>Respuesta de <c>gradereport_user_get_grade_items</c>.</summary>
public sealed class MoodleGradeItemsResponse
{
    public List<MoodleUserGrades> UserGrades { get; set; } = [];
}

/// <summary>Calificaciones de un usuario en un curso.</summary>
public sealed class MoodleUserGrades
{
    public long CourseId { get; set; }
    public long UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public List<MoodleGradeItem> GradeItems { get; set; } = [];
}

/// <summary>
/// Un ítem del libro de calificaciones (un ejercicio, una tarea, el total del curso...).
/// La nota oficial es <see cref="GradeFormatted"/> / <see cref="GradeRaw"/>, ya calculada
/// por Moodle — no intentes recomputarla desde tablas crudas.
/// </summary>
public sealed class MoodleGradeItem
{
    public long Id { get; set; }

    /// <summary>Nombre del ítem (null en algunos ítems como el total del curso).</summary>
    public string? ItemName { get; set; }

    /// <summary>Tipo: course, category, mod, manual...</summary>
    public string? ItemType { get; set; }

    /// <summary>Módulo cuando ItemType=mod: assign, quiz, etc.</summary>
    public string? ItemModule { get; set; }

    /// <summary>Id del course module (para correlacionar con la actividad).</summary>
    public long? CmId { get; set; }

    /// <summary>Nota numérica cruda (puede ser null si no hay calificación).</summary>
    public double? GradeRaw { get; set; }

    /// <summary>Nota tal como Moodle la muestra (respeta escalas, decimales, letras).</summary>
    public string? GradeFormatted { get; set; }

    /// <summary>Porcentaje formateado por Moodle.</summary>
    public string? PercentageFormatted { get; set; }

    public double? GradeMin { get; set; }
    public double? GradeMax { get; set; }
}
