using System.Data.Common;

namespace SleevePocket.Core.Abstractions.Persistence;

/// <summary>
/// Creates ADO.NET connections to the on-device SQLite database used for local, offline-first
/// persistence. Implemented per-platform (e.g. by the MAUI app) so Core stays free of any
/// concrete database provider dependency.
/// </summary>
public interface ISqliteConnectionFactory
{
    /// <summary>
    /// Full path to the local SQLite database file.
    /// </summary>
    string DatabasePath { get; }

    /// <summary>
    /// Creates a new, unopened connection to the local SQLite database.
    /// </summary>
    DbConnection CreateConnection();
}
