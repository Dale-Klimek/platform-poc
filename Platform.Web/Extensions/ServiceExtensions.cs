using Asp.Versioning;
using Platform.Domain.Interfaces;
using Platform.Web.Infrastructure;
using Platform.Web.Services;

namespace Platform.Web.Extensions;

internal static class ServiceExtensions
{
    internal static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor()
            .AddOpenApi()
            .AddProblemDetails()
            .AddControllers();
        
        services.AddSingleton<IUser, UserService>()
            .AddSingleton(new EntraAppIdentifier("", "Platform", "Platform"))
            .AddScoped(sp =>
            {
                var identifier = sp.GetRequiredService<UserService>();
                return identifier.EntraUser;
            });
        services.AddExceptionHandler<DomainExceptionHandler>();

        services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddApiExplorer(options =>
            {
                // Group and expose descriptions as "v1", "v2", etc. and replace the {version} segment in routes
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });
        services.AddEndpointsApiExplorer();
        
        
        return services;
    }
}