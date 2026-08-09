using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SleevePocket.Core.Configuration;

namespace SleevePocket.Core.DependencyInjection;

/// <summary>
/// Registers Core-layer services shared by both the mobile app and the API. Persistence and
/// HTTP client implementations are registered by the hosting project (App/Api), since those are
/// platform- or host-specific concerns.
/// </summary>
public static class CoreServiceCollectionExtensions
{
    /// <summary>
    /// Adds domain/application-level services and options from Core to the service collection.
    /// </summary>
    public static IServiceCollection AddSleevePocketCore(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ApiClientOptions>()
            .Bind(configuration.GetSection(ApiClientOptions.SectionName))
            .ValidateDataAnnotations();

        return services;
    }
}
