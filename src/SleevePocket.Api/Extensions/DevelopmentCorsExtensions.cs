namespace SleevePocket.Api.Extensions;

/// <summary>
/// Registers a permissive, development-only CORS policy so the MAUI Blazor Hybrid app (and any
/// future web-based client) can call this API while running locally. Origins are read from
/// configuration so they can be adjusted per developer machine without code changes.
/// </summary>
public static class DevelopmentCorsExtensions
{
    public const string PolicyName = "SleevePocketDevelopmentClients";

    public static IServiceCollection AddDevelopmentCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                if (allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                }
            });
        });

        return services;
    }
}
