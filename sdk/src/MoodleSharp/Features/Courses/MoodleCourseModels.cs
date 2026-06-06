namespace MoodleSharp.Features.Courses;

/// <summary>Sección de un curso (devuelta por <c>core_course_get_contents</c>).</summary>
public sealed class MoodleCourseSection
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Section { get; set; }
    public bool Visible { get; set; }
    public List<MoodleCourseModule> Modules { get; set; } = [];
}

/// <summary>Actividad/recurso dentro de una sección (una tarea, un cuestionario...).</summary>
public sealed class MoodleCourseModule
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Tipo de módulo: assign, quiz, resource, forum...</summary>
    public string ModName { get; set; } = string.Empty;

    /// <summary>Id de la instancia del módulo (p. ej. el assignid para mod_assign).</summary>
    public long Instance { get; set; }

    public bool Visible { get; set; }
}
