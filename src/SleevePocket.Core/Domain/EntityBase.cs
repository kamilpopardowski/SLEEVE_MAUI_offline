namespace SleevePocket.Core.Domain;

/// <summary>
/// Base type for domain entities. Provides identity and audit timestamps shared by
/// future domain models (e.g. albums, listening sessions).
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// Unique identifier for the entity, assigned client-side so records can be created offline.
    /// </summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// UTC timestamp of when the entity was first created.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// UTC timestamp of the last modification, if any. Useful for future sync/conflict resolution.
    /// </summary>
    public DateTimeOffset? UpdatedAtUtc { get; set; }
}
