# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Qué es este repositorio

Dos partes independientes que juntas forman un laboratorio de integración con Moodle:

1. **Lab Docker de Moodle** (raíz): `docker-compose.yml` + `scripts/` levantan Moodle, MariaDB y Adminer para pruebas.
2. **Solución .NET** (`sdk/`): `MoodleSharp` (SDK reutilizable / paquete NuGet) + `MoodleSharp.DevApi` (arnés de pruebas con FastEndpoints). El SDK es un cliente genérico de los **Web Services REST de Moodle**.

El SDK consume Moodle **vía Web Services, NO accediendo directo a la base de datos**. Es una decisión deliberada: las escrituras directas rompen integridad (un usuario vive en ~135 tablas, contraseñas con hash propio, eventos/caché que no se disparan) y las notas son valores *computados* por Moodle. La BD solo se inspecciona para diagnóstico (Adminer / puerto 3306).

## Comandos

### Lab Docker (desde la raíz)
```bash
# Requiere un archivo .env (cópialo de env.example). El entorno bloquea escribir .env* desde tooling.
docker compose up -d
docker compose ps
docker compose config            # verifica que las variables del .env se resuelven

# Habilitar/actualizar Web Services REST + token (IDEMPOTENTE). SIEMPRE como daemon (ver gotchas).
docker compose exec -T -u daemon moodle php < scripts/init-webservices.php

# CLI de Moodle (configuración). SIEMPRE -u daemon y con MSYS_NO_PATHCONV en Git Bash.
MSYS_NO_PATHCONV=1 docker compose exec -T -u daemon moodle php /opt/bitnami/moodle/admin/cli/cfg.php --name=<clave> --set=<valor>
```

### Solución .NET (desde `sdk/`)
```bash
dotnet build MoodleSharp.slnx                              # .NET 10 genera .slnx, NO .sln
dotnet run --project src/MoodleSharp.DevApi                # DevApi en http://localhost:5039, Swagger en /swagger
dotnet pack src/MoodleSharp/MoodleSharp.csproj -c Release  # empaquetar el SDK como NuGet
```
No hay proyecto de tests todavía.

## Arquitectura del SDK

El núcleo es un **invocador genérico**: `IMoodleApiInvoker.CallAsync<TResponse>(function, parameters)` ([Http/MoodleApiInvoker.cs](sdk/src/MoodleSharp/Http/MoodleApiInvoker.cs)). Toda función de Moodle pasa por ahí — agregar una nueva es **un modelo + un método**, sin tocar plomería HTTP. Tres piezas resuelven las peculiaridades de Moodle:

- **`MoodleParameterEncoder`**: aplana objetos .NET al formato de corchetes de Moodle (`criteria[0][key]=...`) serializando a `JsonNode` y recorriendo el árbol.
- **`MoodleApiException`**: Moodle responde **HTTP 200 incluso ante errores** (el error va en el body JSON con `exception`/`errorcode`). El invocador lo detecta y lo eleva tipado. Si una llamada "falla" pero el SDK lanza esta excepción, el SDK está funcionando — el error es de Moodle/config, no del SDK.
- Deserialización **case-insensitive**: `firstname` de Moodle mapea a `FirstName` sin `JsonPropertyName`.

Las capacidades se organizan por feature (vertical slice) bajo `Features/`: `Users`, `Enrolments`, `Courses`, `Grades`. La fachada `IMoodleClient` las agrupa y expone `.Api` (el invocador crudo) como vía de escape para funciones aún no envueltas. Registro en DI: `AddMoodleClient(IConfiguration)` o `AddMoodleClient(Action<MoodleOptions>)` ([DependencyInjection/MoodleServiceCollectionExtensions.cs](sdk/src/MoodleSharp/DependencyInjection/MoodleServiceCollectionExtensions.cs)).

La DevApi expone una vertical slice por endpoint bajo `Features/` (FastEndpoints puro, sin MediatR), cada una ejercita el SDK contra el Moodle real.

### Modelo de autenticación (importante)
El **token de Moodle es una credencial de servicio** que el backend usa server-side; no es por-usuario. El SDK NO lleva auth de cliente: el JWT que autentica a los usuarios finales vive en la app consumidora (p. ej. SINAI), que por dentro usa el token de servicio. No metas JWT en el SDK.

### Configuración
Sección `"Moodle"` (`BaseUrl`, `Token`, `Timeout`, `RestEndpoint`). En producción se sobreescribe por variables de entorno con `__`: `Moodle__BaseUrl`, `Moodle__Token`. El token en `appsettings.Development.json` es solo de laboratorio.

## Gotchas críticos (lecciones caras — respétalos)

- **Windows + Docker Desktop → volúmenes nombrados obligatorios.** Los bind mounts a carpetas de Windows cuelgan el arranque de Moodle (Bitnami corre `setfacl` sobre ~30k archivos y WSL2 no soporta bien ACLs POSIX). El compose YA usa named volumes (`mariadb_data`, `moodle_data`, `moodledata_data`). No los conviertas a bind mounts.
- **Ejecuta el CLI de Moodle SIEMPRE como `-u daemon`, nunca root.** `docker compose exec` corre como root por defecto; los archivos de caché que escribe quedan root-owned y Apache (usuario `daemon`) no puede escribir → `invaliddatarootpermissions` en las llamadas a web services. Si ya pasó: `docker compose exec moodle chown -R daemon:daemon /bitnami/moodledata`.
- **Git Bash (MSYS) reescribe rutas POSIX.** Antepón `MSYS_NO_PATHCONV=1` a cualquier `docker compose exec ... /opt/...` o convertirá `/opt/...` en `C:/Program Files/Git/opt/...`.
- **`.slnx`, no `.sln`.** .NET 10 crea solución en formato XML; compila con `MoodleSharp.slnx`.
- **FastEndpoints 8.x** mueve las respuestas a la propiedad `Send.`: usa `Send.OkAsync(...)` / `Send.NotFoundAsync(...)` (no `SendOkAsync`). `ThrowError(...)` sigue igual.
- **`debugdisplay` debe quedar en `0`.** Con `1`, Moodle inyecta mensajes de debug en las respuestas y corrompe el JSON de los web services.
- **El entorno bloquea escribir archivos `.env*`** desde tooling; usa/edita `env.example` y renómbralo a `.env` manualmente.
- **`dotnet run` en background deja procesos huérfanos** (`MoodleSharp.DevApi.exe`) que bloquean el DLL en el siguiente build y el puerto. Si ejecutas en background, ejecuta el DLL desde su carpeta `bin/` (donde está el `appsettings`) y mata por nombre: `taskkill //F //IM MoodleSharp.DevApi.exe`.

## Imagen de Moodle

Se usa `bitnamilegacy/moodle` (Moodle 5.0.x). La imagen `bitnami/moodle` fue deprecada por Broadcom (ago/2025) y movida al repo `bitnamilegacy`, congelada y sin parches. Es adecuada para este lab de integración, **no para producción**.
