using SteelCityAIBuildathon;
using SteelCityAIBuildathon.Services;
using SteelCityAIBuildathon.Shared;
using SteelCityAIBuildathon.Shared.Services;
using SteelCityAIBuildathonData.Data;
using BlazorWASMEntityFrameworkSQLite;
using BlazorWASMEntityFrameworkSQLite.DbStorageProviders;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<BrowserRoot>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});
builder.Services.AddMudServices();
builder.Services.AddSingleton<IDownloadFile, DownloadFileService>();

// Reuse the package's CacheStorage provider, and include each snapshot in the async save.
builder.Services.AddSingleton<IDbStorageProvider, CacheStorage>();
builder.Services.AddSingleton<BrowserDatabasePersistence<SteelCityAIBuildathonDbContext>>();
// The optional data-context coordinator is supplied only by the browser host.
builder.Services.AddSingleton<IAsyncSaveCoordinator>(services => services.GetRequiredService<BrowserDatabasePersistence<SteelCityAIBuildathonDbContext>>());
builder.Services.AddDbContextFactory<SteelCityAIBuildathonDbContext>(options => options.UseSqlite($"Data Source={BrowserDatabasePersistence<SteelCityAIBuildathonDbContext>.DatabaseFilename};Pooling=False"));
builder.Services.AddSingleton<IFrameworkDbContextFactory<SteelCityAIBuildathonDbContext>, DbContextFactoryAdapter<SteelCityAIBuildathonDbContext>>();
builder.Services.AddSingleton<SteelCityAIBuildathonUserPrefService>();
builder.Services.AddSingleton<INotificationService, NotificationService>();
builder.Services.AddSingleton<IUpdateAvailableComponent, UpdateAvailableComponentService>();

var host = builder.Build();

await host.RunAsync();
