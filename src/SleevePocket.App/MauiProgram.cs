using Microsoft.Extensions.Logging;
using SleevePocket.App.Data;
using SleevePocket.App.Services;

namespace SleevePocket.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "sleeve.db");
        builder.Services.AddSingleton(new SleeveDatabase(dbPath));
        builder.Services.AddSingleton<CollectionService>();
        builder.Services.AddSingleton<ListeningService>();

        var app = builder.Build();

        app.Services.GetRequiredService<SleeveDatabase>()
            .InitialiseAsync().GetAwaiter().GetResult();

        return app;
    }
}
