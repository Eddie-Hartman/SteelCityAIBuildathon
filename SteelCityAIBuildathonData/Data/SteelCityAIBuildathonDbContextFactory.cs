using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SteelCityAIBuildathonData.Data;

public class SteelCityAIBuildathonDbContextFactory : IDesignTimeDbContextFactory<SteelCityAIBuildathonDbContext>
{

    public SteelCityAIBuildathonDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SteelCityAIBuildathonDbContext>();
        optionsBuilder.UseSqlite("Data Source=SteelCityAIBuildathon.db");

        return new SteelCityAIBuildathonDbContext(optionsBuilder.Options);
    }
}
