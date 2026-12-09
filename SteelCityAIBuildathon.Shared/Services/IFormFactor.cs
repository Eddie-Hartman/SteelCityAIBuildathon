namespace SteelCityAIBuildathon.Shared.Services;

/// <summary>
/// Interface for getting the form factor and platform in case there is a need for platform specific code beyond injected services.
/// </summary>
public interface IFormFactor
{
    public string GetFormFactor();
    public string GetPlatform();
}
