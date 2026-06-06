# MoodleSharp

SDK de .NET para consumir los **Web Services REST de Moodle**, más una Web API de
pruebas (FastEndpoints) para ejercitarlo en desarrollo.

## Estructura

```
MoodleSharp.slnx
├── src/MoodleSharp/          → SDK reutilizable (paquete NuGet). Cliente Moodle genérico.
└── src/MoodleSharp.DevApi/   → Arnés de pruebas con FastEndpoints. NO es producción.
```

El SDK **no conoce SINAI**: es un cliente de Moodle genérico. La orquestación de los
casos de uso (vincular usuario, importar notas) vive en el consumidor; la DevApi
solo los simula para probar.

## SDK: organización por feature (vertical slice)

```
src/MoodleSharp/
├── Configuration/MoodleOptions.cs      → BaseUrl, Token, Timeout
├── Http/
│   ├── IMoodleApiInvoker.cs            → CallAsync<T>(function, params)  ← punto único de invocación
│   ├── MoodleApiInvoker.cs            → POST form-encoded + manejo de errores Moodle
│   ├── MoodleParameterEncoder.cs      → aplana objetos al formato criteria[0][key]=...
│   └── MoodleApiException.cs          → Moodle responde 200 con error en el body; se eleva tipado
├── Features/
│   ├── Users/        → core_user_get_users_by_field
│   ├── Enrolments/   → core_enrol_get_users_courses
│   ├── Courses/      → core_course_get_contents
│   └── Grades/       → gradereport_user_get_grade_items (nota YA calculada por Moodle)
├── IMoodleClient.cs / MoodleClient.cs → fachada (Users/Enrolments/Courses/Grades + Api crudo)
└── DependencyInjection/                → AddMoodleClient(...)
```

## Uso (en cualquier app .NET, incluida SINAI)

```csharp
// Program.cs
builder.Services.AddMoodleClient(builder.Configuration); // lee sección "Moodle"
// o en código:
builder.Services.AddMoodleClient(o => { o.BaseUrl = "http://localhost:8088"; o.Token = "..."; });
```

```jsonc
// appsettings.json
"Moodle": {
  "BaseUrl": "http://localhost:8088",
  "Token": "<wstoken del servicio integration_api>"
}
```

```csharp
// Inyecta IMoodleClient y úsalo:
var user   = await moodle.Users.FindByEmailAsync("alumno@example.com");
var cursos = await moodle.Enrolments.GetUserCoursesAsync(user!.Id);
var notas  = await moodle.Grades.GetUserGradeItemsAsync(courseId, user.Id);
```

## Cómo extender (agregar una función de Moodle)

Gracias al invocador genérico, sumar una función es **un modelo + un método**, sin tocar HTTP:

```csharp
// 1) Modelo de respuesta
public sealed class MoodleAssignment { public long Id { get; set; } public string Name { get; set; } = ""; }

// 2) En el cliente del feature correspondiente:
public Task<List<MoodleAssignment>> GetAssignmentsAsync(long courseId, CancellationToken ct = default)
    => _invoker.CallAsync<List<MoodleAssignment>>(
           "mod_assign_get_assignments",
           new { courseids = new[] { courseId } }, ct);
```

¿Algo aún no envuelto? Vía de escape sin esperar nueva versión del SDK:
```csharp
var raw = await moodle.Api.CallAsync<JsonElement>("core_webservice_get_site_info");
```

## DevApi (pruebas)

```bash
dotnet run --project src/MoodleSharp.DevApi --urls http://localhost:5080
# Swagger: http://localhost:5080/swagger
```

Endpoints (prefijo `/api`):

| Método | Ruta | Función Moodle |
|--------|------|----------------|
| POST | `/api/moodle/users/lookup` | core_user_get_users_by_field |
| GET  | `/api/moodle/users/{userId}/courses` | core_enrol_get_users_courses |
| GET  | `/api/moodle/courses/{courseId}/contents` | core_course_get_contents |
| GET  | `/api/moodle/courses/{courseId}/users/{userId}/grades` | gradereport_user_get_grade_items |

## Empaquetar como NuGet

```bash
dotnet pack src/MoodleSharp/MoodleSharp.csproj -c Release
```
