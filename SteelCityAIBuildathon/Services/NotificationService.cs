using SteelCityAIBuildathon.Shared.Services;
using Microsoft.JSInterop;

namespace SteelCityAIBuildathon.Services;

public class NotificationService : INotificationService
{
    private readonly IJSRuntime _runtime;

    public NotificationService(IJSRuntime runtime) => _runtime = runtime;

    public async Task SendNotification(int secondsDelay) => await _runtime.InvokeVoidAsync("blazorHelpers.sendNotification", secondsDelay);
}
