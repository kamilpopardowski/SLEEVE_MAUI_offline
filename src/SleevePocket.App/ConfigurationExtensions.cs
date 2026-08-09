using Microsoft.Extensions.Configuration;

namespace SleevePocket.App;

/// <summary>
/// Loads the app's bundled <c>appsettings.json</c> (packaged as a MauiAsset under
/// Resources/Raw) into the MAUI configuration pipeline. MAUI apps don't read appsettings.json
/// automatically the way ASP.NET Core hosts do, so it's loaded explicitly here from the app
/// package.
/// </summary>
public static class ConfigurationExtensions
{
    public static IConfigurationBuilder AddAppSettings(this IConfigurationBuilder configurationBuilder)
    {
        using var stream = FileSystem.OpenAppPackageFileAsync("appsettings.json").GetAwaiter().GetResult();
        return configurationBuilder.AddJsonStream(stream);
    }
}
