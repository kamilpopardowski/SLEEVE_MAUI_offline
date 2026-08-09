using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SleevePocket.App.Infrastructure.Http;
using SleevePocket.App.Infrastructure.Persistence;
using SleevePocket.Core.Abstractions.Http;
using SleevePocket.Core.Abstractions.Persistence;
using SleevePocket.Core.Configuration;
using SleevePocket.Core.DependencyInjection;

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

		builder.Configuration.AddAppSettings();

		builder.Services.AddMauiBlazorWebView();

		// Domain/application services and configuration bindings shared with the API.
		builder.Services.AddSleevePocketCore(builder.Configuration);

		// SQLite infrastructure for future offline-first local persistence.
		builder.Services.AddSingleton<ISqliteConnectionFactory, SqliteConnectionFactory>();

		// Typed HTTP client for talking to the SleevePocket API; base address/timeout come from
		// ApiClientOptions (bound from appsettings.json's "Api" section).
		builder.Services.AddHttpClient<ISleeveApiClient, SleeveApiClient>((serviceProvider, client) =>
		{
			var options = serviceProvider.GetRequiredService<IOptions<ApiClientOptions>>().Value;
			client.BaseAddress = new Uri(options.BaseAddress);
			client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
		});

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
