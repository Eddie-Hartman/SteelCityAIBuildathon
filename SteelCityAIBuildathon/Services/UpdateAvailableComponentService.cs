using SteelCityAIBuildathon.Layout;
using SteelCityAIBuildathon.Shared.Services;

namespace SteelCityAIBuildathon.Services;

public class UpdateAvailableComponentService : IUpdateAvailableComponent
{
    public Type? GetUpdateAvailableComponentType() => typeof(UpdateAvailableDetector);
}
