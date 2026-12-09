using SteelCityAIBuildathonData.Data;
using Microsoft.EntityFrameworkCore;

namespace SteelCityAIBuildathon.Shared.Services;

public sealed class SteelCityAIBuildathonUserPrefService(IFrameworkDbContextFactory<SteelCityAIBuildathonDbContext> factory)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private Configuration _configuration = new();

    public async Task<Configuration> InitializeAsync()
    {
        await _gate.WaitAsync();
        try
        {
            await using var context = await factory.CreateDbContextAsync();
            var configuration = await context.Configurations.FirstOrDefaultAsync();
            if (configuration is null)
            {
                configuration = new Configuration();
                context.Configurations.Add(configuration);
                await context.SaveChangesAsync();
            }
            _configuration = configuration;
            return GetConfiguration();
        }
        finally
        {
            _gate.Release();
        }
    }

    // Return a copy so a caller cannot change cached preferences before a successful save.
    public Configuration GetConfiguration() => new()
    {
        Id = _configuration.Id,
        EnableDarkMode = _configuration.EnableDarkMode
    };

    public async Task UpdateConfigurationAsync(Configuration newConfiguration)
    {
        await _gate.WaitAsync();
        try
        {
            await using var context = await factory.CreateDbContextAsync();
            var existing = await context.Configurations.FirstOrDefaultAsync();
            if (existing is null)
            {
                existing = new Configuration();
                context.Configurations.Add(existing);
            }
            existing.EnableDarkMode = newConfiguration.EnableDarkMode;
            await context.SaveChangesAsync();
            _configuration = existing;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Configuration?> GetFirstConfigurationAsync()
    {
        await using var context = await factory.CreateDbContextAsync();
        return await context.Configurations.AsNoTracking().FirstOrDefaultAsync();
    }
}
