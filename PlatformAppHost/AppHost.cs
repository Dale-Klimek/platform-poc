using Projects;

var builder = DistributedApplication.CreateBuilder(args);

//builder.AddProject<Platform_Web>("platform-web");

var sql = builder.AddSqlServer("sql-server");
var coreDatabase = sql.AddDatabase("Core");
var legacyDatabase = sql.AddDatabase("Legacy");
var redis = builder.AddRedis("redis");

var migration = builder.AddProject<Platform_MigrationService>("platform-migration")
    .WaitFor(sql)
    .WithReference(coreDatabase)
    .WithReference(legacyDatabase);

var webApp = builder.AddProject<Platform_Web>("platform-web")
    .WaitForCompletion(migration)
    .WithReference(coreDatabase)
    .WithReference(legacyDatabase);

builder.Build().Run();