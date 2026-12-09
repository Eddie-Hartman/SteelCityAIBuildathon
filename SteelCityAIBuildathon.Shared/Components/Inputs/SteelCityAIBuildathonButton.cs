using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace SteelCityAIBuildathon.Shared.Components.Inputs;

public class SteelCityAIBuildathonButton : MudButton
{
    public async override Task SetParametersAsync(ParameterView parameters)
    {
        Variant = Variant.Filled;
        Color = Color.Primary;
        await base.SetParametersAsync(parameters);
    }
}
