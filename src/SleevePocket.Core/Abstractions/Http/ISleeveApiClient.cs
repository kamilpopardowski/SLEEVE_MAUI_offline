using SleevePocket.Contracts.Health;

namespace SleevePocket.Core.Abstractions.Http;

/// <summary>
/// Abstraction over calls to the SleevePocket backend API. Kept minimal for now; future
/// synchronization and data-access methods will be added here as features are implemented.
/// </summary>
public interface ISleeveApiClient
{
    /// <summary>
    /// Calls the API health endpoint to verify connectivity and service availability.
    /// </summary>
    Task<HealthCheckResponse> GetHealthAsync(CancellationToken cancellationToken = default);
}
