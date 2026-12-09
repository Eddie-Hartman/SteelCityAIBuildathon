using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace SteelCityAIBuildathon.Shared.Components;

/// <summary>Shared defaults for tables; standard MudBlazor columns, selection and paging remain available.</summary>
[CascadingTypeParameter(nameof(T))]
public class SteelCityAIBuildathonDataGrid<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] T> : MudDataGrid<T>
{
    public SteelCityAIBuildathonDataGrid()
    {
        Filterable = true;
        FilterMode = DataGridFilterMode.ColumnFilterRow;
        FilterCaseSensitivity = DataGridFilterCaseSensitivity.CaseInsensitive;
    }
}
