using SteelCityAIBuildathonHybrid.Services;
using SteelCityAIBuildathon.Shared.Services;
using Microsoft.Extensions.Logging;
using SteelCityAIBuildathonData.Data;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using CommunityToolkit.Maui;

namespace SteelCityAIBuildathonHybrid;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Add device-specific services used by the SteelCityAIBuildathonHybrid.Shared project
        builder.Services.AddSingleton<IFormFactor, FormFactor>();
        builder.Services.AddScoped<HttpClient>();
        builder.Services.AddMudServices();
        builder.Services.AddSingleton<IDownloadFile, DownloadFileService>();

        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "SteelCityAIBuildathon.db");
        builder.Services.AddDbContextFactory<SteelCityAIBuildathonDbContext>(options =>
        {
            options.UseSqlite($"Filename={dbPath}");
        });
        builder.Services.AddSingleton<IFrameworkDbContextFactory<SteelCityAIBuildathonDbContext>>(services =>
            new DbContextFactoryAdapter<SteelCityAIBuildathonDbContext>(
                services.GetRequiredService<IDbContextFactory<SteelCityAIBuildathonDbContext>>(),
                services.GetRequiredService<IDownloadFile>(), dbPath));
        builder.Services.AddSingleton<SteelCityAIBuildathonUserPrefService>();
        builder.Services.AddSingleton<INotificationService, NotificationService>();
        builder.Services.AddSingleton<IUpdateAvailableComponent, UpdateAvailableComponentService>();

        builder.Services.AddMauiBlazorWebView();


        var appBuild = builder.Build();

        // Perform EF migrations
        var dbService = appBuild.Services.GetRequiredService<IFrameworkDbContextFactory<SteelCityAIBuildathonDbContext>>();
        using (SteelCityAIBuildathonDbContext context = dbService.CreateDbContextAsync().GetAwaiter().GetResult())
        {
            context.Database.Migrate();
        }

        // Set up services that need instantiated.
        var userPrefService = appBuild.Services.GetRequiredService<SteelCityAIBuildathonUserPrefService>();
        userPrefService.InitializeAsync().GetAwaiter().GetResult();

        return appBuild;
    }
}
