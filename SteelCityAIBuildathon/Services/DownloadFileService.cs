using SteelCityAIBuildathon.Shared.Services;
using Microsoft.JSInterop;

namespace SteelCityAIBuildathon.Services;

public class DownloadFileService : IDownloadFile
{
    private readonly IJSRuntime _runtime;

    public DownloadFileService(IJSRuntime runtime) => _runtime = runtime;

    public async Task DownloadFile(byte[] file, string fileName)
    {
        using var streamRef = new DotNetStreamReference(new MemoryStream(file));
        await _runtime.InvokeVoidAsync("blazorHelpers.downloadFileFromStream", fileName, streamRef);
    }
}
