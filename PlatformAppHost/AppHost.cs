using Projects;
using Platform.Internal.Shared;

var builder = DistributedApplication.CreateBuilder(args);

//builder.AddProject<Platform_Web>("platform-web");

var sql = builder.AddSqlServer("sql-server");
var coreDatabase = sql.AddDatabase("core-database", Constants.CoreConnectionStringName);
var legacyDatabase = sql.AddDatabase("legacy-database", Constants.LegacyConnectionStringName);
var redis = builder.AddRedis("redis");

var migration = builder.AddProject<Platform_MigrationService>("platform-migration")
    .WaitFor(sql)
    .WithReference(coreDatabase, Constants.CoreConnectionStringName)
    .WithReference(legacyDatabase, Constants.LegacyConnectionStringName);

var webApp = builder.AddProject<Platform_Web>("platform-web")
    .WaitForCompletion(migration)
    .WithReference(coreDatabase, Constants.CoreConnectionStringName)
    .WithReference(legacyDatabase, Constants.LegacyConnectionStringName);

builder.Build().Run();