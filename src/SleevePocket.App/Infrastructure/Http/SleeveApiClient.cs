using System.Net.Http.Json;
using SleevePocket.Contracts.Health;
using SleevePocket.Core.Abstractions.Http;

namespace SleevePocket.App.Infrastructure.Http;

/// <summary>
/// Typed HTTP client for calling the SleevePocket API. The base address and timeout are
/// configured via <see cref="SleevePocket.Core.Configuration.ApiClientOptions"/> when this
/// client is registered in <see cref="MauiProgram"/>.
/// </summary>
public sealed class SleeveApiClient(HttpClient httpClient) : ISleeveApiClient
{
    public async Task<HealthCheckResponse> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetFromJsonAsync<HealthCheckResponse>("api/health", cancellationToken)
            .ConfigureAwait(false);

        return response ?? throw new InvalidOperationException("The API returned an empty health check response.");
    }
}
