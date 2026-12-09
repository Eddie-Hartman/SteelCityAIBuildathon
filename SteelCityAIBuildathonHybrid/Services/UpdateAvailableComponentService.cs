using SteelCityAIBuildathon.Shared.Services;

namespace SteelCityAIBuildathonHybrid.Services;

public class UpdateAvailableComponentService : IUpdateAvailableComponent
{
    // This could be implemented to show in Android, iOS, etc. when the app has an update available in the corresponding app store.
    public Type? GetUpdateAvailableComponentType() => null;
}
