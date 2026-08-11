using SQLite;

namespace SleevePocket.Core.Models;

public sealed class ListeningSession
{
    [PrimaryKey]
    public Guid Id { get; set; }
    public Guid AlbumId { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? FinishedAtUtc { get; set; }
}
