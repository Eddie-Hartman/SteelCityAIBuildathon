using SteelCityAIBuildathonData.Data;
using BlazorWASMEntityFrameworkSQLite;
using Microsoft.EntityFrameworkCore;

namespace SteelCityAIBuildathon.Services;

/// <summary>Includes the browser snapshot in the awaited EF save operation.</summary>
public sealed class BrowserDatabasePersistence<TContext>(IDbStorageProvider storage) : IAsyncSaveCoordinator
    where TContext : DbContext
{
    // Keep the original package convention so existing generated apps retain their data.
    public static string DatabaseFilename => $"{typeof(TContext).Name}.db";
    private readonly SemaphoreSlim _gate = new(1, 1);
    private volatile bool _requiresReload;

    public void EnsureAvailable()
    {
        if (_requiresReload)
        {
            throw new IOException("The browser database could not be saved. Reload this page to restore the last saved copy before continuing.");
        }
    }

    public async Task<int> SaveAsync(DbContext context, Func<Task<int>> saveChanges, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            EnsureAvailable();
            if (context.Database.CurrentTransaction is not null)
            {
                throw new InvalidOperationException("Use the transaction provided by SaveChangesAsync for browser writes. Explicit transactions require a snapshot after their commit.");
            }
            // Wrap the entire EF call: failures in DetectChanges and concurrency checks must
            // release the gate too, even when EF does not invoke an interceptor callback.
            int result = await saveChanges();
            // SQLite has committed already; finish persistence even if the UI cancels now.
            await SaveSnapshotAsync(context);
            return result;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<TResult> ExecuteExclusiveAsync<TResult>(Func<Task<TResult>> operation)
    {
        await _gate.WaitAsync();
        try
        {
            EnsureAvailable();
            return await operation();
        }
        finally
        {
            _gate.Release();
        }
    }

    // Call only while holding the shared gate (EF save, initialization, restore, or clear).
    internal async Task SaveSnapshotAsync(DbContext context)
    {
        try
        {
            await context.Database.CloseConnectionAsync();
            if (!await storage.SaveAsync(DatabaseFilename))
            {
                throw new IOException("Browser storage did not save the database.");
            }
        }
        catch (Exception error)
        {
            _requiresReload = true;
            throw new IOException("The browser database could not be saved. Reload this page to restore the last saved copy before continuing.", error);
        }
    }

    internal void RequireReload() => _requiresReload = true;
}
