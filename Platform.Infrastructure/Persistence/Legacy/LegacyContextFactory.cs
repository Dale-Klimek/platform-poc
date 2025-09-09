using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Platform.Infrastructure.Persistence.Legacy;

internal sealed class LegacyContextFactory : IDesignTimeDbContextFactory<LegacyContext>
{
    public LegacyContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        var connectionString = config.GetConnectionString("LegacyConnection");
        var options = new DbContextOptionsBuilder<LegacyContext>()
            .UseAzureSql(connectionString, 
                x => x.GetOptions("dbo")).Options;

        return new LegacyContext(options);
    }
}