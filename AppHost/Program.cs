using Projects;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<SteelCityAIBuildathon>("steelcityaibuildathon", "SteelCityAIBuildathon").WithEndpoint("https", e =>
{
    e.IsProxied = false;
});

await builder.Build().RunAsync();
