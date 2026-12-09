using Microsoft.EntityFrameworkCore;

namespace SteelCityAIBuildathon.Shared.Services;

/// <summary>
/// Interface for DbContextFactory so different implementations can be used for different platforms as needed.
/// </summary>
/// <typeparam name="TContext"></typeparam>
public interface IFrameworkDbContextFactory<TContext> where TContext : DbContext
{
    Task<TContext> CreateDbContextAsync();

    /// <summary>
    /// Restore a database from a backup in the form of a byte[]
    /// </summary>
    /// <param name="arrayBuffer">Byte[] of database to restore</param>
    /// <returns>Whether the restore was successful or not.</returns>
    Task<bool> ManualRestore(byte[] arrayBuffer);

    Task<string?> GetDatabaseLocation();

    Task ClearData();

    Task DownloadBackup(string backupPath);
}
