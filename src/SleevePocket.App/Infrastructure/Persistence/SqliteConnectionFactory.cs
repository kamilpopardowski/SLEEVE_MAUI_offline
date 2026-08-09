using System.Data.Common;
using Microsoft.Data.Sqlite;
using SleevePocket.Core.Abstractions.Persistence;

namespace SleevePocket.App.Infrastructure.Persistence;

/// <summary>
/// Creates connections to the on-device SQLite database that will back offline-first local
/// persistence (albums, listening sessions, sync outbox, etc. in future work). The database file
/// lives in the app's sandboxed data directory so it survives app restarts but is removed on
/// uninstall.
/// </summary>
public sealed class SqliteConnectionFactory : ISqliteConnectionFactory
{
    private const string DatabaseFileName = "sleevepocket.db3";

    public SqliteConnectionFactory()
    {
        DatabasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
    }

    public string DatabasePath { get; }

    public DbConnection CreateConnection() => new SqliteConnection($"Data Source={DatabasePath}");
}
