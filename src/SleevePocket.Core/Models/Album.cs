using SQLite;

namespace SleevePocket.Core.Models;

public sealed class Album
{
    [PrimaryKey]
    public Guid Id { get; set; }
    public string Artist { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Format { get; set; } = string.Empty;
}
