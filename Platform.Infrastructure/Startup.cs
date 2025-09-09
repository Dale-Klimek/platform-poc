using EntityFramework.Exceptions.SqlServer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Mediator;
using Platform.Application.AssetClassFeature.Persistence;
using Platform.Application.AssetGroupFeature.Persistence;
using Platform.Application.Common.Interfaces;
using Platform.Infrastructure.BackgroundServices;
using Platform.Infrastructure.Decorators;
using Platform.Infrastructure.Persistence.Common;
using Platform.Infrastructure.Persistence.Common.Interceptors;
using Platform.Infrastructure.Persistence.Core;
using Platform.Infrastructure.Persistence.Core.Repositories;
using Platform.Infrastructure.Persistence.Core.Services;
using Platform.Infrastructure.Persistence.Legacy;
using Platform.Infrastructure.Persistence.Legacy.Repositories;
using IFinalizeReservationService = Platform.Application.Common.Interfaces.IFinalizeReservationService;

namespace Platform.Infrastructure;

public static class Startup
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string coreConnectionString, string legacyConnectionString)
    {
        services.AddSingleton(TimeProvider.System)
            .AddSingleton<IFinalizeReservationService, FinalizeReservationService>()
            .AddSingleton<OutboxNotifier>(sp => new OutboxNotifier())
            .AddSingleton<IOutboxNotifier>(sp => sp.GetRequiredService<OutboxNotifier>())
            .AddSingleton<IOutboxNotified>(sp => sp.GetRequiredService<OutboxNotifier>())
            .AddSingleton<ISqlConnectionFactory>(new SqlConnectionFactory(coreConnectionString, legacyConnectionString))
            .AddScoped<ICoreAssetGroupRepository, CoreAssetGroupRepository>()
            .AddScoped<ICoreAssetClassRepository, CoreAssetClassRepository>()
            .AddScoped<ILegacyAssetTypeRepository, LegacyAssetTypeRepository>()
            .AddScoped<ILegacyAssetClassRepository, LegacyAssetClassRepository>();
        
        services.AddSingleton(typeof(IRepositoryUnitFactory<>), typeof(RepositoryUnitFactory<>));
        services.AddSingleton(typeof(IReservationService<,>), typeof(ReservationService<,>));
        
        // Decorate all notification handlers; decorator no-ops if marker doesn’t match
        services.Decorate(typeof(INotificationHandler<>), typeof(PhaseFilterNotificationHandlerDecorator<>));
        
        SetupDatabase(services, coreConnectionString, legacyConnectionString);
        services.AddHostedService<OutboxFinalizerService>();
        return services;    
    }
    
    private static void SetupDatabase(IServiceCollection services, string coreConnectionString, string legacyConnectionString)
    {
        services.AddSingleton<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        services.AddSingleton<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

        services.AddDbContextFactory<CoreContext>((sp, options) =>
        {
            options.UseAzureSql(coreConnectionString);
            options.UseExceptionProcessor();
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
        });
        
        services.AddDbContextFactory<LegacyContext>((sp, options) =>
        {
            options.UseAzureSql(legacyConnectionString);
            options.UseExceptionProcessor();
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
        });
        
    }

    internal static AzureSqlDbContextOptionsBuilder GetOptions(this AzureSqlDbContextOptionsBuilder builder,
        string schemaName)
    {
        builder.MigrationsHistoryTable(HistoryRepository.DefaultTableName, schemaName);
        return builder;
    }
    
    public static DbContext GetCoreContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<CoreContext>()
            .UseAzureSql(connectionString, x => x.GetOptions("dbo")).Options;
        return new CoreContext(options);
    }

    public static DbContext GetLegacyContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<LegacyContext>()
            .UseAzureSql(connectionString, x => x.GetOptions("dbo")).Options;
        return new LegacyContext(options);
    }
}

