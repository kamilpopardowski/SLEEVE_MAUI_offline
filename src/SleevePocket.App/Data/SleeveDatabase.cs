using SQLite;
using SleevePocket.Core.Models;

namespace SleevePocket.App.Data;

public sealed class SleeveDatabase
{
    private readonly SQLiteAsyncConnection _connection;

    public SleeveDatabase(string dbPath)
    {
        _connection = new SQLiteAsyncConnection(dbPath);
    }

    public async Task InitialiseAsync()
    {
        await _connection.CreateTableAsync<Album>();
        await _connection.CreateTableAsync<ListeningSession>();
        await SeedAsync();
    }

    private async Task SeedAsync()
    {
        if (await _connection.Table<Album>().CountAsync() > 0)
            return;

        var albums = new List<Album>
        {
            new() { Id = Guid.NewGuid(), Artist = "Megadeth",       Title = "Rust in Peace",           Year = 1990, Format = "Vinyl" },
            new() { Id = Guid.NewGuid(), Artist = "Alice in Chains", Title = "Dirt",                    Year = 1992, Format = "CD" },
            new() { Id = Guid.NewGuid(), Artist = "Soundgarden",     Title = "Superunknown",            Year = 1994, Format = "Vinyl" },
            new() { Id = Guid.NewGuid(), Artist = "Tool",            Title = "Ænima",                   Year = 1996, Format = "CD" },
            new() { Id = Guid.NewGuid(), Artist = "Pantera",         Title = "Vulgar Display of Power", Year = 1992, Format = "Vinyl" },
            new() { Id = Guid.NewGuid(), Artist = "Metallica",       Title = "The Black Album",         Year = 1991, Format = "Vinyl" },
            new() { Id = Guid.NewGuid(), Artist = "Nirvana",         Title = "Nevermind",               Year = 1991, Format = "CD" },
            new() { Id = Guid.NewGuid(), Artist = "Pearl Jam",       Title = "Ten",                     Year = 1991, Format = "Cassette" },
        };

        await _connection.InsertAllAsync(albums);
    }

    // Albums

    public Task<List<Album>> GetAlbumsAsync() =>
        _connection.Table<Album>().OrderBy(a => a.Artist).ToListAsync();

    public async Task<Album?> GetAlbumByIdAsync(Guid id) =>
        await _connection.FindAsync<Album>(id);

    // Sessions

    public async Task<ListeningSession?> GetActiveSessionAsync() =>
        await _connection.Table<ListeningSession>()
            .Where(s => s.FinishedAtUtc == null)
            .FirstOrDefaultAsync();

    public async Task<ListeningSession?> GetSessionByIdAsync(Guid id) =>
        await _connection.FindAsync<ListeningSession>(id);

    public Task InsertSessionAsync(ListeningSession session) =>
        _connection.InsertAsync(session);

    public Task UpdateSessionAsync(ListeningSession session) =>
        _connection.UpdateAsync(session);

    public async Task<List<SessionView>> GetCompletedSessionsAsync()
    {
        var sessions = (await _connection.Table<ListeningSession>()
            .Where(s => s.FinishedAtUtc != null)
            .ToListAsync())
            .OrderByDescending(s => s.StartedAtUtc)
            .ToList();

        var albums = (await _connection.Table<Album>().ToListAsync())
            .ToDictionary(a => a.Id);

        return sessions
            .Where(s => albums.ContainsKey(s.AlbumId))
            .Select(s => new SessionView
            {
                SessionId   = s.Id,
                AlbumId     = s.AlbumId,
                Artist      = albums[s.AlbumId].Artist,
                Title       = albums[s.AlbumId].Title,
                StartedAtUtc  = s.StartedAtUtc,
                FinishedAtUtc = s.FinishedAtUtc
            })
            .ToList();
    }
}
