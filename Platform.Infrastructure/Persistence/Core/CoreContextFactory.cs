using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Platform.Infrastructure.Persistence.Core;

internal sealed class CoreContextFactory : IDesignTimeDbContextFactory<CoreContext>
{
    public CoreContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        var connectionString = config.GetConnectionString("CoreConnection");
        var options = new DbContextOptionsBuilder<CoreContext>()
            .UseAzureSql(connectionString, 
                x => x.GetOptions("dbo")).Options;
        return new CoreContext(options);
    }
}