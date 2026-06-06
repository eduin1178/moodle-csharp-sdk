# Integración Moodle — Lab Docker + SDK .NET

Entorno completo para integrarse con Moodle desde una aplicación .NET. Incluye:

- Un **laboratorio Docker** que levanta Moodle, su base de datos y un explorador web de la BD.
- **MoodleSharp**, un SDK de .NET que consume los Web Services REST de Moodle, más una Web API de pruebas (`MoodleSharp.DevApi`) para ejercitarlo.

```
┌──────────────┐   JWT propio   ┌──────────────────┐  wstoken (servicio)  ┌──────────────┐
│ Web / Móvil  │ ─────────────► │  Tu backend      │ ───────────────────► │   Moodle     │
│  (SINAI)     │                │  (usa MoodleSharp)│   Web Services REST  │              │
└──────────────┘                └──────────────────┘                      └──────────────┘
```

El SDK habla con Moodle **solo por Web Services**, nunca contra la base de datos directamente. Las escrituras directas rompen integridad (un usuario se reparte en decenas de tablas, contraseñas con hash propio, eventos y caché que no se disparan) y las calificaciones son valores que Moodle **calcula**. La BD solo se inspecciona para diagnóstico.

## Componentes y puertos

| Servicio | URL / Acceso (desarrollo) | Descripción |
|----------|---------------------------|-------------|
| Moodle | http://localhost:8088 | Aplicación Moodle (imagen `bitnamilegacy`) |
| Adminer | http://localhost:8081 | Explorador web de la base de datos |
| MariaDB | localhost:3306 | Base de datos (expuesta al host) |
| MoodleSharp.DevApi | http://localhost:5039 — Swagger en `/swagger` | Arnés de pruebas del SDK |

Los puertos del lab se definen en `.env`. Si 80/443 están ocupados, ya vienen configurados puertos altos (8088/4431).

## Requisitos

- **Docker Desktop** (con WSL2 en Windows).
- **.NET SDK 10** (`dotnet --version` → 10.x).

---

## Puesta en marcha — Desarrollo

### 1. Levantar el lab de Moodle

```bash
# 1. Crea tu .env a partir del ejemplo y cambia los valores *_Ch4nge_Me
cp env.example .env            # Linux/macOS
Copy-Item env.example .env     # Windows / PowerShell

# 2. Levanta el stack
docker compose up -d

# 3. Verifica
docker compose ps              # los tres servicios en 'Up'; mariadb 'healthy'
```

> La primera vez, Moodle tarda ~1–2 min en instalarse (copia de código + instalación en BD). Hecho cuando el log muestra `** Starting Apache **`.

Credenciales de administrador: las que pusiste en `.env` (`MOODLE_USERNAME` / `MOODLE_PASSWORD`).

### 2. Habilitar los Web Services REST y obtener el token

Los Web Services no se activan por variable de entorno. Un script idempotente lo deja todo listo (activa REST, crea el servicio `integration_api`, expone funciones y emite un token):

```bash
docker compose exec -T -u daemon moodle php < scripts/init-webservices.php
```

> **Ejecuta SIEMPRE con `-u daemon`.** Si lo corres como root (el usuario por defecto de `docker compose exec`), Moodle deja archivos de caché con dueño root y Apache deja de poder escribir → error `invaliddatarootpermissions`. El script imprime el **TOKEN** al final; cópialo.

### 3. Configurar y ejecutar la DevApi

Pon el token en la configuración de la DevApi. Para desarrollo local, lo recomendado es **User Secrets** (fuera del repositorio):

```bash
cd sdk/src/MoodleSharp.DevApi
dotnet user-secrets init
dotnet user-secrets set "Moodle:BaseUrl" "http://localhost:8088"
dotnet user-secrets set "Moodle:Token" "<el-token-del-paso-2>"
```

> Alternativa rápida (solo lab): editar la sección `"Moodle"` de `appsettings.Development.json`. No subas tokens reales al repositorio.

Ejecuta:

```bash
cd sdk
dotnet run --project src/MoodleSharp.DevApi
# Abre http://localhost:5039/swagger
```

Endpoints disponibles (prefijo `/api`):

| Método | Ruta | Función Moodle |
|--------|------|----------------|
| POST | `/api/moodle/users/lookup` | `core_user_get_users_by_field` |
| GET | `/api/moodle/users/{userId}/courses` | `core_enrol_get_users_courses` |
| GET | `/api/moodle/courses/{courseId}/contents` | `core_course_get_contents` |
| GET | `/api/moodle/courses/{courseId}/users/{userId}/grades` | `gradereport_user_get_grade_items` |

---

## Puesta en marcha — Producción

En producción cambian tres cosas: el **servidor Moodle**, **cómo se obtiene/guarda el token** y **cómo consume tu app el SDK**.

### Servidor Moodle

La imagen `bitnamilegacy` de este lab está **congelada y sin parches de seguridad**: no la uses en producción. Despliega un Moodle mantenido (hosting gestionado, build desde el código oficial, o una imagen mantenida) sobre **HTTPS**. Si lo orquestas con contenedores, usa **volúmenes nombrados o almacenamiento gestionado** para `moodledata` y la base de datos — nunca bind mounts a un sistema de archivos de Windows.

### Token de Web Services

1. Crea un **usuario de servicio dedicado** en Moodle (no uses `admin`).
2. Asígnale un rol con las **capacidades mínimas** que tus funciones necesiten (`webservice/rest:use` + permisos de lectura de usuarios/cursos/notas).
3. Autorízalo en el servicio externo (`integration_api`).
4. Emite el token: `Administración del sitio → Servidor → Servicios web → Administrar tokens → Crear token`. Cópialo **una vez**.
   - Alternativa programática (para rotación): `POST /login/token.php` con `username`, `password` y `service=integration_api`.
5. Guárdalo en tu **gestor de secretos** y revócalo/rota si se compromete.

### Consumo desde tu backend (.NET)

Empaqueta el SDK y publícalo (NuGet privado o referencia de proyecto):

```bash
dotnet pack sdk/src/MoodleSharp/MoodleSharp.csproj -c Release
```

En tu app:

```csharp
builder.Services.AddMoodleClient(builder.Configuration); // lee la sección "Moodle"
```

La configuración se inyecta por **variables de entorno** (sobreescriben cualquier `appsettings.json`), usando `__` como separador:

```bash
Moodle__BaseUrl=https://moodle.tudominio.com
Moodle__Token=<token-del-gestor-de-secretos>
```

De dónde salen esas variables depende de tu plataforma: secrets de Docker/Kubernetes, Azure Key Vault, AWS Secrets Manager, etc.

> El **JWT que autentica a tus usuarios** vive en tu backend, no en el SDK. Tu app valida el JWT del cliente y, por dentro, usa el token de servicio de Moodle.

---

## Estructura del proyecto

```
.
├── docker-compose.yml          # Moodle + MariaDB + Adminer
├── env.example                 # Plantilla de variables (renombrar a .env)
├── scripts/
│   └── init-webservices.php    # Activa WS REST, crea servicio y token (idempotente)
└── sdk/
    ├── MoodleSharp.slnx
    ├── README.md               # Detalle del SDK y cómo extenderlo
    └── src/
        ├── MoodleSharp/         # SDK (paquete NuGet)
        └── MoodleSharp.DevApi/  # Web API de pruebas (FastEndpoints)
```

Para detalle del SDK (organización por feature, cómo agregar funciones nuevas, fachada e invocador), consulta [sdk/README.md](sdk/README.md).

---

## Solución de problemas

| Síntoma | Causa / Solución |
|---------|------------------|
| `invalid reference format` al hacer `up` | Falta el archivo `.env`. Cópialo de `env.example`. |
| Moodle queda `Up` pero no responde; el log se detiene en `Persisting Moodle installation` | Bind mount en Windows: `setfacl` se cuelga. El compose ya usa volúmenes nombrados; no los cambies a carpetas locales. |
| `ERR_EMPTY_RESPONSE` / `HTTP 000` en el puerto de Moodle | Apache aún no arrancó (instalación en curso) o el puerto está ocupado. Revisa `docker compose logs moodle`. |
| `invaliddatarootpermissions` al llamar Web Services | Se ejecutó un CLI de Moodle como root. Repara: `docker compose exec moodle chown -R daemon:daemon /bitnami/moodledata`. Ejecuta el CLI con `-u daemon`. |
| El CLI dice `Could not open input file: C:/Program Files/Git/...` | Git Bash reescribe rutas. Antepón `MSYS_NO_PATHCONV=1`. |
| `MoodleApiException` desde el SDK | El SDK funciona: Moodle devolvió un error (lo lee del body). Mira `Message`/`ErrorCode`. Suele faltar agregar la función al servicio o falta una capacidad del usuario del token. |
| Las respuestas de Web Services traen "basura" antes del JSON | `debugdisplay` activo en Moodle. Déjalo en `0`. |
