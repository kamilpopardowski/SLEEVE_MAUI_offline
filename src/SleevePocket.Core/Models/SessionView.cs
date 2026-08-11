namespace SleevePocket.Core.Models;

public sealed class SessionView
{
    public Guid SessionId { get; set; }
    public Guid AlbumId { get; set; }
    public string Artist { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime? FinishedAtUtc { get; set; }
}
