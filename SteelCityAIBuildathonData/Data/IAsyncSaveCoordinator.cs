using Microsoft.EntityFrameworkCore;

namespace SteelCityAIBuildathonData.Data;

/// <summary>Lets a host include durable storage in the complete async save operation.</summary>
public interface IAsyncSaveCoordinator
{
    Task<int> SaveAsync(DbContext context, Func<Task<int>> saveChanges, CancellationToken cancellationToken = default);
}
