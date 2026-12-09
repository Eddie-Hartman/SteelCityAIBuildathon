using SteelCityAIBuildathon.Shared.Services;
using CommunityToolkit.Maui.Storage;

namespace SteelCityAIBuildathonHybrid.Services;

public class DownloadFileService : IDownloadFile
{
    public async Task DownloadFile(byte[] file, string fileName) => await FileSaver.Default.SaveAsync(fileName, new MemoryStream(file));
}
