namespace SteelCityAIBuildathon.Shared.Services;

public interface INotificationService
{
    public Task SendNotification(int secondsDelay);
}
