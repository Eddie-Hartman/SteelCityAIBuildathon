using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace SteelCityAIBuildathonData.Data;

/// <summary>Checks and migrates a separate backup copy before live data is replaced.</summary>
public static class DatabaseBackup
{
    public static async Task<byte[]> PrepareAsync<TContext>(byte[] bytes, IDbContextFactory<TContext> factory)
        where TContext : DbContext
    {
        if (bytes.Length < 16 || !bytes.AsSpan(0, 16).SequenceEqual("SQLite format 3\0"u8))
        {
            throw new InvalidDataException("Choose a valid SQLite database backup.");
        }

        string temporaryPath = Path.Combine(Path.GetTempPath(), $"restore-{Guid.NewGuid():N}.db");
        try
        {
            await File.WriteAllBytesAsync(temporaryPath, bytes);
            await using (var connection = new SqliteConnection($"Data Source={temporaryPath};Pooling=False"))
            {
                await connection.OpenAsync();
                await using var check = connection.CreateCommand();
                check.CommandText = "PRAGMA quick_check;";
                if (!string.Equals(await check.ExecuteScalarAsync() as string, "ok", StringComparison.Ordinal))
                {
                    throw new InvalidDataException("The backup failed the SQLite integrity check.");
                }
            }

            await using (var context = await factory.CreateDbContextAsync())
            {
                context.Database.SetConnectionString($"Data Source={temporaryPath};Pooling=False");
                var known = context.Database.GetMigrations().ToArray();
                var applied = (await context.Database.GetAppliedMigrationsAsync()).ToArray();
                if (applied.Length == 0 || applied.Length > known.Length || !applied.SequenceEqual(known.Take(applied.Length)))
                {
                    throw new InvalidDataException("The backup does not have a compatible migration history for this app.");
                }

                await context.Database.MigrateAsync();
                await context.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=DELETE;");
                await context.Database.CloseConnectionAsync();
            }
            return await File.ReadAllBytesAsync(temporaryPath);
        }
        finally
        {
            File.Delete(temporaryPath);
            File.Delete(temporaryPath + "-wal");
            File.Delete(temporaryPath + "-shm");
        }
    }
}
