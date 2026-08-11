using SleevePocket.App.Data;
using SleevePocket.Core.Models;

namespace SleevePocket.App.Services;

public sealed class ListeningService
{
    private readonly SleeveDatabase _database;

    public ListeningService(SleeveDatabase database)
    {
        _database = database;
    }

    public async Task<bool> HasActiveSessionAsync() =>
        await _database.GetActiveSessionAsync() is not null;

    public async Task<SessionView?> GetActiveSessionViewAsync()
    {
        var session = await _database.GetActiveSessionAsync();
        if (session is null)
            return null;

        var album = await _database.GetAlbumByIdAsync(session.AlbumId);
        if (album is null)
            return null;

        return ToView(session, album);
    }

    public async Task<ListeningSession> StartSessionAsync(Guid albumId)
    {
        var session = new ListeningSession
        {
            Id           = Guid.NewGuid(),
            AlbumId      = albumId,
            StartedAtUtc = DateTime.UtcNow
        };

        await _database.InsertSessionAsync(session);
        return session;
    }

    public async Task FinishSessionAsync(Guid sessionId)
    {
        var session = await _database.GetSessionByIdAsync(sessionId);
        if (session is null)
            return;

        session.FinishedAtUtc = DateTime.UtcNow;
        await _database.UpdateSessionAsync(session);
    }

    public Task<List<SessionView>> GetCompletedSessionsAsync() =>
        _database.GetCompletedSessionsAsync();

    private static SessionView ToView(ListeningSession session, Album album) => new()
    {
        SessionId     = session.Id,
        AlbumId       = session.AlbumId,
        Artist        = album.Artist,
        Title         = album.Title,
        StartedAtUtc  = session.StartedAtUtc,
        FinishedAtUtc = session.FinishedAtUtc
    };
}
