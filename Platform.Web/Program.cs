using Scalar.AspNetCore;
using Platform.Application;
using Platform.Infrastructure;
using Platform.Internal.Shared;
using Platform.Web.Endpoints;
using Platform.Web.Extensions;


var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// builder.Services.AddOpenApi(); // default "v1"
// builder.Services.AddOpenApi("v2"); // additional document for version "v2"
// builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddControllers();
var coreConnectionString = builder.Configuration.GetConnectionString(Constants.CoreConnectionStringName) ?? throw new InvalidOperationException("Core connection string is not set");
var legacyConnectionString = builder.Configuration.GetConnectionString(Constants.LegacyConnectionStringName) ?? throw new InvalidOperationException("Legacy connection string is not set");
builder.Services.AddApplication();
builder.Services.AddWebServices();
builder.Services.AddInfrastructure(coreConnectionString, legacyConnectionString);

// builder.Services.AddSingleton<IUser, UserService>();
// builder.Services.AddScoped(sp =>
// {
//     var identfier = sp.GetRequiredService<UserService>();
//     return identfier.EntraUser;
// });
// builder.Services.AddHttpContextAccessor();
// builder.Services.AddSingleton(new EntraAppIdentifier("", "Platform", "Platform"));
// builder.Services.AddExceptionHandler<DomainExceptionHandler>();
// builder.Services.AddProblemDetails();

// API Versioning for minimal APIs (URL segment reader for /v{version} routes)
// builder.Services.AddApiVersioning(options =>
// {
//     options.DefaultApiVersion = new ApiVersion(1, 0);
//     options.AssumeDefaultVersionWhenUnspecified = true;
//     options.ReportApiVersions = true;
//     options.ApiVersionReader = new UrlSegmentApiVersionReader();
// }).AddApiExplorer(options =>
// {
//     // Group and expose descriptions as "v1", "v2", etc. and replace the {version} segment in routes
//     options.GroupNameFormat = "'v'VVV";
//     options.SubstituteApiVersionInUrl = true;
// });
// builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseExceptionHandler();

app.MapDefaultEndpoints();

app.MapOpenApi();
// Configure Scalar with known documents so users can select versions without typing
app.MapScalarApiReference(options =>
{
    options.AddDocument("v1", "Platform API v1");
    //options.AddDocument("v2", "Platform API v2");
}); // http://localhost:5226/scalar

// Attach versioned AssetClass endpoints
app.MapAssetClassEndpoints();

// MVC controllers (versioned via URL segment)
app.MapControllers();

app.MapGet("/", () => "Hello World!");

app.Run();