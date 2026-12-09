using SteelCityAIBuildathon.Shared.Services;
using SteelCityAIBuildathonData.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace SteelCityAIBuildathonHybrid.Services;

public sealed class DbContextFactoryAdapter<TContext>(
    IDbContextFactory<TContext> factory,
    IDownloadFile downloadFileService,
    string databasePath) : IFrameworkDbContextFactory<TContext> where TContext : DbContext
{
    public Task<TContext> CreateDbContextAsync() => factory.CreateDbContextAsync();

    public async Task<bool> ManualRestore(byte[] arrayBuffer)
    {
        byte[] prepared = await DatabaseBackup.PrepareAsync(arrayBuffer, factory);
        string temporaryPath = TemporaryDatabasePath();
        try
        {
            await File.WriteAllBytesAsync(temporaryPath, prepared);
            CopyDatabase(temporaryPath, databasePath);
            return true;
        }
        finally
        {
            DeleteTemporaryDatabase(temporaryPath);
        }
    }

    public Task<string?> GetDatabaseLocation() => Task.FromResult<string?>(databasePath);

    public async Task ClearData()
    {
        string temporaryPath = TemporaryDatabasePath();
        try
        {
            await using (TContext context = await factory.CreateDbContextAsync())
            {
                context.Database.SetConnectionString(ConnectionString(temporaryPath));
                await context.Database.MigrateAsync();
            }
            CopyDatabase(temporaryPath, databasePath);
        }
        finally
        {
            DeleteTemporaryDatabase(temporaryPath);
        }
    }

    public async Task DownloadBackup(string backupPath)
    {
        string temporaryPath = TemporaryDatabasePath();
        try
        {
            CopyDatabase(databasePath, temporaryPath);
            // Export one complete file, including committed pages still in the live WAL.
            using (var backup = new SqliteConnection(ConnectionString(temporaryPath)))
            {
                backup.Open();
                using var command = backup.CreateCommand();
                command.CommandText = "PRAGMA journal_mode=DELETE;";
                command.ExecuteNonQuery();
            }
            byte[] file = await File.ReadAllBytesAsync(temporaryPath);
            await downloadFileService.DownloadFile(file, Path.GetFileName(databasePath));
        }
        finally
        {
            DeleteTemporaryDatabase(temporaryPath);
        }
    }

    private static void CopyDatabase(string sourcePath, string destinationPath)
    {
        using var source = new SqliteConnection(ConnectionString(sourcePath, SqliteOpenMode.ReadOnly));
        using var destination = new SqliteConnection(ConnectionString(destinationPath));
        try
        {
            source.Open();
            // SQLite owns the destination transaction, locks, and journals. Never replace an
            // open file or delete live sidecars: pooled and active connections still refer to it.
            source.BackupDatabase(destination);
        }
        catch (SqliteException error) when (error.SqliteErrorCode is 5 or 6)
        {
            throw new IOException("The database is in use. Finish other database operations and try again.", error);
        }
    }

    private static string ConnectionString(string path, SqliteOpenMode mode = SqliteOpenMode.ReadWriteCreate) =>
        new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = mode,
            Pooling = false
        }.ToString();

    private string TemporaryDatabasePath() =>
        Path.Combine(Path.GetDirectoryName(databasePath)!, $".database-{Guid.NewGuid():N}.db");

    private static void DeleteTemporaryDatabase(string path)
    {
        File.Delete(path);
        File.Delete(path + "-wal");
        File.Delete(path + "-shm");
        File.Delete(path + "-journal");
    }
}
