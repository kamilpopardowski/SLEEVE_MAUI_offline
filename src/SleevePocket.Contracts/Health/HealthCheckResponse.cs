namespace SleevePocket.Contracts.Health;

/// <summary>
/// Shared contract describing the outcome of an API health check.
/// Used by the API to respond and by clients (e.g. the mobile app) to deserialize the response.
/// </summary>
/// <param name="Status">A short status indicator, e.g. "Healthy".</param>
/// <param name="TimestampUtc">The UTC time at which the health check was evaluated.</param>
/// <param name="Version">The API version reporting the status.</param>
public sealed record HealthCheckResponse(string Status, DateTimeOffset TimestampUtc, string Version);
