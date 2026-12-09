namespace SteelCityAIBuildathon.Shared.Services;

public interface IDownloadFile
{
    public Task DownloadFile(byte[] file, string fileName);
}
