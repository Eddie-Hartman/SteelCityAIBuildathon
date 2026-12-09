# SteelCityAIBuildathon

This is a starter for the Steel City AI build-a-thon, generated from the AppFramework .NET template. The only pages included are framework samples; the workshop problem will define the app features.

## Quick start

Install the .NET 10 SDK. Then run these commands from this directory:

```sh
dotnet workload install wasm-tools
dotnet run --project SteelCityAIBuildathon/SteelCityAIBuildathon.csproj --launch-profile http
```

Open the localhost URL printed by the app. This is the fastest route for the workshop; WebAssembly tools are required to link the browser SQLite library, but you do not need the MAUI workloads or Aspire dashboard to work on the browser app. Start in `SteelCityAIBuildathon.Shared/Pages/Index.razor` when requirements arrive.

## Architecture

- `SteelCityAIBuildathon` is the Blazor WebAssembly progressive web app.
- `SteelCityAIBuildathon.Shared` contains Razor components, pages, layouts, and shared
  client-facing services.
- `SteelCityAIBuildathonData` contains the Entity Framework Core SQLite model and
  migrations.
- `SteelCityAIBuildathonHybrid` hosts the shared UI in .NET MAUI on Android, iOS, Mac
  Catalyst, and Windows.
- `AppHost` is the .NET Aspire orchestration project and the recommended web
  development entry point.

MudBlazor supplies the component library. The web project uses
BlazorWASMEntityFrameworkSQLite to run SQLite and apply EF Core migrations in the
browser.

## Prerequisites

- .NET 10 SDK
- `wasm-tools` workload for WebAssembly builds
- the applicable .NET MAUI workloads for hybrid targets

Restore workloads and packages from the solution directory:

```powershell
dotnet tool restore
dotnet workload restore .\SteelCityAIBuildathon.slnx
dotnet restore .\SteelCityAIBuildathon.slnx
```

## Run the web app

Use Aspire to launch the PWA and its developer dashboard:

```powershell
dotnet run --project .\AppHost\AppHost.csproj
```

Or run the PWA directly:

```powershell
dotnet run --project .\SteelCityAIBuildathon\SteelCityAIBuildathon.csproj
```

## Run the hybrid app

Choose a target supported by your development machine. For example, on Windows:

```powershell
dotnet build .\SteelCityAIBuildathonHybrid\SteelCityAIBuildathonHybrid.csproj -f net10.0-windows10.0.19041.0
```

Visual Studio can launch the MAUI project using its platform-specific debug
profiles.

## Database migrations

The template includes example entities and migrations. Add an entity class to
`SteelCityAIBuildathonData/Data`, expose it as a `DbSet` on `SteelCityAIBuildathonDbContext`, then
create a migration from the solution directory using the pinned local tool:

```powershell
dotnet tool restore
dotnet ef migrations add "Describe the change" --project .\SteelCityAIBuildathonData --context SteelCityAIBuildathonDbContext
dotnet ef migrations has-pending-model-changes --project .\SteelCityAIBuildathonData --context SteelCityAIBuildathonDbContext
dotnet ef migrations script --project .\SteelCityAIBuildathonData --context SteelCityAIBuildathonDbContext --output migration.sql
```

Remove unused example entities and migrations only before the application has user data.
After release, evolve the model through new migrations and test upgrades from older backups.
Keep both clients on the same migration set so browser and native databases
remain compatible.

## Persistence and file-handling defaults

Use short-lived contexts from IFrameworkDbContextFactory and await SaveChangesAsync. Browser
saves include the Cache Storage snapshot. If storage fails, the app requires reload before
more database work so a later save cannot silently include the failed operation. The browser
holds an exclusive tab lock for its database; use HTTPS or localhost in a browser supporting
Web Locks and Cache Storage. The original database name is retained when adopting these changes.

Raw SQL writes, ExecuteUpdate/ExecuteDelete, and caller-managed transactions do not automatically
receive a durable snapshot. Coordinate these explicitly if an application needs them. Both
synchronous SaveChanges overloads are blocked; explicit transactions around browser SaveChangesAsync
are rejected because their later commit would occur after the automatic snapshot.

The multimedia page demonstrates complete, disposed file reads with a 32 MiB per-file limit,
error feedback, and the shared SteelCityAIBuildathonDataGrid with column filtering enabled. Its
in-memory payload table and whole-database snapshots are intended for small collections. For
large media libraries, query metadata separately and load payloads on demand. For bulk selection
or queues, use the grid's FilteredItems across all pages and explain selection across filters.

The settings page supports one SQLite database, with a 256 MiB backup limit. Restore validates
SQLite integrity and compatible migration history and migrates a staged copy before replacement.
Native restore and clear copy through SQLite's online backup API so SQLite manages active
connections and journals; a conflicting write transaction produces a retryable error. Native
downloads include committed WAL data in a standalone file. Keep contexts short-lived and reload
application state after restore. A multi-database application must implement a complete coordinated
backup workflow. Test browser
saves across reloads and separately verify native hosts and published PWA/offline behavior.

## Before shipping

- Replace the neutral shared `app-icon.svg` favicon/PWA icon and the native .NET sample icon and splash screen with your own branding.
- Review the MAUI `ApplicationId` and signing/store configuration.
- Decide whether to enable analytics in `SteelCityAIBuildathon/wwwroot/index.html`.
- Review the opt-in [GitHub Actions web publish and IIS deployment examples](docs/github-actions/README.md)
  and configure them for your environment before enabling them.
- Deploy the web project's `dotnet publish` output. Verify the published service worker enables
  caching and smoke-test offline startup.
- Implement platform notifications in the hybrid project if the app requires
  them.

## Useful resources

- [Blazor documentation](https://learn.microsoft.com/aspnet/core/blazor/)
- [Entity Framework Core documentation](https://learn.microsoft.com/ef/core/)
- [MudBlazor](https://mudblazor.com/)
- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [.NET Aspire documentation](https://learn.microsoft.com/dotnet/aspire/)

## Code style

The generated `.editorconfig` prefers braces and expanded C# blocks, including C# in
Razor components. Missing braces use the IDE0011 warning; indentation is left to your
editor. Review inline Razor and catch/finally blocks when formatting because the CLI
formatter does not cover every case. Update these rules as the application's code
preferences evolve.
