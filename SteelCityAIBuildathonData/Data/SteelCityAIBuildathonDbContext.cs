using Microsoft.EntityFrameworkCore;

namespace SteelCityAIBuildathonData.Data;

public class SteelCityAIBuildathonDbContext : DbContext
{
    private readonly IAsyncSaveCoordinator? _saveCoordinator;

    public SteelCityAIBuildathonDbContext(DbContextOptions<SteelCityAIBuildathonDbContext> opts, IAsyncSaveCoordinator? saveCoordinator = null) : base(opts)
    {
        _saveCoordinator = saveCoordinator;
    }

    protected SteelCityAIBuildathonDbContext(DbContextOptions opts, IAsyncSaveCoordinator? saveCoordinator = null) : base(opts)
    {
        _saveCoordinator = saveCoordinator;
    }

    public DbSet<Configuration> Configurations
    {
        get;
        set;
    }
    public DbSet<Count> Counts
    {
        get;
        set;
    }
    public DbSet<SavedFile> SavedFiles
    {
        get;
        set;
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        SaveChangesAsync(true, cancellationToken);

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default) =>
        _saveCoordinator is null
            ? base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken)
            : _saveCoordinator.SaveAsync(this, () => base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken), cancellationToken);

#pragma warning disable S1133 // Deprecated code should be removed
#pragma warning disable CS0809 // Obsolete member overrides non-obsolete member
    [Obsolete("Use SaveChangesAsync instead.", true)]
    public override int SaveChanges() => throw new InvalidOperationException("Use SaveChangesAsync so browser persistence can complete.");

    [Obsolete("Use SaveChangesAsync instead.", true)]
    public override int SaveChanges(bool acceptAllChangesOnSuccess) => throw new InvalidOperationException("Use SaveChangesAsync so browser persistence can complete.");
#pragma warning restore S1133 // Deprecated code should be removed
#pragma warning restore CS0809 // Obsolete member overrides non-obsolete member
}
