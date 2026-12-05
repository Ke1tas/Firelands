var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver")
    .WithDataVolume();
var database = sqlServer.AddDatabase("vetclinic");

builder.AddProject<Projects.VetClinic_WebApi>("webapi", launchProfileName: "http")
    .WithReference(database)
    .WaitFor(database);

builder.Build().Run();
