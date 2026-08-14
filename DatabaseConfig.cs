using System;
using System.IO;

public static class DatabaseConfig
{
    /// <summary>
    /// Centralized configuration for the SQLite database path and connection string.
    ///
    /// Policy: Use AppContext.BaseDirectory as the canonical runtime directory and
    /// place the database file there. This ensures a deterministic absolute path
    /// regardless of the process working directory or how the application is started.
    ///
    /// The returned path is the absolute path to the database file TicketBooking.db
    /// located under the application's base directory (where the assembly runs).
    /// </summary>
    public static string DatabaseFilePath
    {
        get
        {
            var baseDir = AppContext.BaseDirectory ?? string.Empty;
            var dbPath = Path.Combine(baseDir, "TicketBooking.db");
            return Path.GetFullPath(dbPath);
        }
    }

    public static string ConnectionString => $"Data Source={DatabaseFilePath}";
}
