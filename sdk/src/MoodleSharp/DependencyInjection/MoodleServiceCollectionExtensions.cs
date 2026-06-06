using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MoodleSharp.Configuration;
using MoodleSharp.Features.Courses;
using MoodleSharp.Features.Enrolments;
using MoodleSharp.Features.Grades;
using MoodleSharp.Features.Users;
using MoodleSharp.Http;

namespace MoodleSharp.DependencyInjection;

/// <summary>Registro del SDK de Moodle en el contenedor de DI.</summary>
public static class MoodleServiceCollectionExtensions
{
    /// <summary>
    /// Registra el cliente de Moodle leyendo la configuración desde una sección
    /// (por defecto <c>"Moodle"</c>).
    /// </summary>
    public static IServiceCollection AddMoodleClient(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = MoodleOptions.SectionName)
    {
        services
            .AddOptions<MoodleOptions>()
            .Bind(configuration.GetSection(sectionName))
            .ValidateDataAnnotations();

        return services.AddMoodleClientCore();
    }

    /// <summary>Registra el cliente de Moodle configurándolo en código.</summary>
    public static IServiceCollection AddMoodleClient(
        this IServiceCollection services,
        Action<MoodleOptions> configure)
    {
        services
            .AddOptions<MoodleOptions>()
            .Configure(configure)
            .ValidateDataAnnotations();

        return services.AddMoodleClientCore();
    }

    private static IServiceCollection AddMoodleClientCore(this IServiceCollection services)
    {
        // Invocador como HttpClient tipado: la URL base y el timeout salen de las opciones.
        services.AddHttpClient<IMoodleApiInvoker, MoodleApiInvoker>(static (sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<MoodleOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
            client.Timeout = options.Timeout;
        });

        // Clientes por feature.
        services.AddTransient<IMoodleUsersClient, MoodleUsersClient>();
        services.AddTransient<IMoodleEnrolmentsClient, MoodleEnrolmentsClient>();
        services.AddTransient<IMoodleCoursesClient, MoodleCoursesClient>();
        services.AddTransient<IMoodleGradesClient, MoodleGradesClient>();

        // Fachada.
        services.AddTransient<IMoodleClient, MoodleClient>();

        return services;
    }
}
