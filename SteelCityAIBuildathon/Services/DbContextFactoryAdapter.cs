using SteelCityAIBuildathon.Shared.Services;
using SteelCityAIBuildathonData.Data;
using BlazorWASMEntityFrameworkSQLite;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace SteelCityAIBuildathon.Services;

/// <summary>Uses the package's storage provider with awaited persistence and migrations.</summary>
public sealed class DbContextFactoryAdapter<TContext>(
    IDbContextFactory<TContext> factory,
    IDbStorageProvider storage,
    BrowserDatabasePersistence<TContext> persistence,
    IDownloadFile downloadFileService,
    IJSRuntime js) : IFrameworkDbContextFactory<TContext> where TContext : DbContext
{
    private readonly SemaphoreSlim _initializationGate = new(1, 1);
    private bool _initialized;
    private static string DatabaseFilename => BrowserDatabasePersistence<TContext>.DatabaseFilename;

    public async Task<TContext> CreateDbContextAsync()
    {
        await InitializeAsync();
        persistence.EnsureAvailable();
        return await factory.CreateDbContextAsync();
    }

    private async Task InitializeAsync()
    {
        persistence.EnsureAvailable();
        await _initializationGate.WaitAsync();
        try
        {
            if (_initialized)
            {
                return;
            }

            await using var browser = await js.InvokeAsync<IJSObjectReference>("import", "./browserDatabase.js");
            if (!await browser.InvokeAsync<bool>("acquireDatabaseLock", DatabaseFilename))
            {
                throw new InvalidOperationException("This database is open in another tab. Close that tab, then reload this page.");
            }

            await persistence.ExecuteExclusiveAsync(async () =>
            {
                await storage.InitializeAsync(DatabaseFilename);
                await using var context = await factory.CreateDbContextAsync();
                await context.Database.MigrateAsync();
                // CacheStorage stores one file, so no changes may remain in a separate WAL.
                await context.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=DELETE;");
                await persistence.SaveSnapshotAsync(context);
                return true;
            });
            _initialized = true;
        }
        finally
        {
            _initializationGate.Release();
        }
    }

    public async Task<bool> ManualRestore(byte[] arrayBuffer)
    {
        await InitializeAsync();
        return await persistence.ExecuteExclusiveAsync(async () =>
        {
            // Validate and migrate a separate copy before replacing any existing data.
            byte[] prepared = await DatabaseBackup.PrepareAsync(arrayBuffer, factory);
            try
            {
                await File.WriteAllBytesAsync(DatabaseFilename, prepared);
                await using var context = await factory.CreateDbContextAsync();
                await persistence.SaveSnapshotAsync(context);
                return true;
            }
            catch
            {
                persistence.RequireReload();
                throw;
            }
        });
    }

    public async Task<string?> GetDatabaseLocation()
    {
        await InitializeAsync();
        return DatabaseFilename;
    }

    public async Task ClearData()
    {
        await InitializeAsync();
        await persistence.ExecuteExclusiveAsync(async () =>
        {
            try
            {
                await using var context = await factory.CreateDbContextAsync();
                await context.Database.EnsureDeletedAsync();
                await context.Database.MigrateAsync();
                await context.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=DELETE;");
                await persistence.SaveSnapshotAsync(context);
                return true;
            }
            catch
            {
                persistence.RequireReload();
                throw;
            }
        });
    }

    public async Task DownloadBackup(string backupPath)
    {
        await InitializeAsync();
        await persistence.ExecuteExclusiveAsync(async () =>
        {
            // Read the latest committed file rather than a stale object URL captured by the page.
            byte[] file = await File.ReadAllBytesAsync(DatabaseFilename);
            await downloadFileService.DownloadFile(file, "SteelCityAIBuildathon.db");
            return true;
        });
    }
}
