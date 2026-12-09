using SteelCityAIBuildathon.Shared.Services;

namespace SteelCityAIBuildathon.Services;

public class FormFactor : IFormFactor
{
    public string GetFormFactor()
    {
        return "Web";
    }

    public string GetPlatform()
    {
        return Environment.OSVersion.ToString();
    }
}
