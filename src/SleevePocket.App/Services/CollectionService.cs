using SleevePocket.App.Data;
using SleevePocket.Core.Models;

namespace SleevePocket.App.Services;

public sealed class CollectionService
{
    private readonly SleeveDatabase _database;

    public CollectionService(SleeveDatabase database)
    {
        _database = database;
    }

    public Task<List<Album>> GetAlbumsAsync() => _database.GetAlbumsAsync();
}
