using Microsoft.Extensions.DependencyInjection;
using Platform.Application.AssetClassFeature.Services;
using Platform.Application.AssetGroupFeature.Services;

namespace Platform.Application;

public static class Startup
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAssetClassService, AssetClassService>();
        services.AddScoped<IAssetGroupService, AssetGroupService>();
        
        services.AddMediator(options =>
        {
            options.Assemblies =
            [
        
                //typeof(Infrastructure.Startup),
                typeof(Domain.Startup),
                // typeof(LegacyOutboxEventHandler)
                typeof(Application.Startup)
                
            ];
            //options.GenerateTypesAsInternal = true;
        });

        return services;
    }
}