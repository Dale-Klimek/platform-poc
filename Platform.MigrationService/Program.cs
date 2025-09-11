// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Platform.Infrastructure;
using Platform.MigrationService;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddSource(MigrationRunner.ActivitySourceName));

builder.Services.AddHostedService<Worker>();
var legacyConnectionString = builder.Configuration.GetConnectionString(Platform.Internal.Shared.Constants.LegacyConnectionStringName);
Console.WriteLine(legacyConnectionString);
var platformConnectionString = builder.Configuration.GetConnectionString(Platform.Internal.Shared.Constants.CoreConnectionStringName);
Console.WriteLine(platformConnectionString);
builder.Services.AddKeyedSingleton( Constants.Legacy,(sp, key) =>
{
    var activitySource = new ActivitySource(MigrationRunner.ActivitySourceName);
    using var activity = activitySource.StartActivity("Migrating Legacy Database", ActivityKind.Client);
    try
    {
        return string.IsNullOrEmpty(legacyConnectionString) ? 
            throw new InvalidOperationException("Legacy connection string is not set") : 
            Startup.GetLegacyContext(legacyConnectionString);
    }
    catch (Exception e)
    {
        activity?.AddException(e);
        throw;
    }

    
});

builder.Services.AddKeyedSingleton( Constants.Core,(sp, key) =>
{
    var activitySource = new ActivitySource(MigrationRunner.ActivitySourceName);
    using var activity = activitySource.StartActivity("Migrating Platform Database", ActivityKind.Client);
    try
    {
        return string.IsNullOrEmpty(platformConnectionString) ? 
            throw new InvalidOperationException("Platform connection string is not set") : 
            Startup.GetCoreContext(platformConnectionString);
    }
    catch (Exception e)
    {
        activity?.AddException(e);
        throw;
    }

    
});


var host = builder.Build();

await host.RunAsync();