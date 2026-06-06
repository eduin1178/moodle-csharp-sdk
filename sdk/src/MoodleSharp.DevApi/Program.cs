using FastEndpoints;
using FastEndpoints.Swagger;
using MoodleSharp.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// SDK de Moodle: lee la sección "Moodle" de appsettings.
builder.Services.AddMoodleClient(builder.Configuration);

// FastEndpoints + documentación Swagger para probar en el navegador.
builder.Services
    .AddFastEndpoints()
    .SwaggerDocument(o =>
    {
        o.DocumentSettings = s =>
        {
            s.Title = "MoodleSharp DevApi";
            s.Version = "v1";
            s.Description = "Arnés de pruebas de integración del SDK MoodleSharp. No es producción.";
        };
    });

var app = builder.Build();

app.UseFastEndpoints(c => c.Endpoints.RoutePrefix = "api");
app.UseSwaggerGen();

app.Run();
