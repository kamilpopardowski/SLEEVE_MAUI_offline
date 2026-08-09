namespace SleevePocket.Core.Configuration;

/// <summary>
/// Options binding for outbound HTTP calls the mobile app makes to the SleevePocket API.
/// Bound from configuration section <see cref="SectionName"/>.
/// </summary>
public sealed class ApiClientOptions
{
    public const string SectionName = "Api";

    /// <summary>
    /// Base address of the SleevePocket API (e.g. "https://api.sleevepocket.dev/").
    /// </summary>
    public string BaseAddress { get; set; } = string.Empty;

    /// <summary>
    /// Timeout, in seconds, applied to outbound HTTP requests.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;
}
