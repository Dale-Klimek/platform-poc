using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Platform.MigrationService;

public class Worker(
    IServiceProvider serviceProvider,
    IHostApplicationLifetime hostApplicationLifetime) : BackgroundService
{
    
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var legacyTask = RunLegacyMigration(cancellationToken);
        var coreTask = RunCoreMigration(cancellationToken);
        await Task.WhenAll(legacyTask, coreTask);
        hostApplicationLifetime.StopApplication();
    }

    private async Task RunLegacyMigration(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredKeyedService<DbContext>(Constants.Legacy);
        var migrationRunner = new MigrationRunner();
        await migrationRunner.RunMigration("Migrating Legacy Database", dbContext, cancellationToken);
    }

    private async Task RunCoreMigration(CancellationToken cancellationToken)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredKeyedService<DbContext>(Constants.Core);
        var migrationRunner = new MigrationRunner();
        await migrationRunner.RunMigration("Migrating Platform Database", dbContext, cancellationToken);
    }
}