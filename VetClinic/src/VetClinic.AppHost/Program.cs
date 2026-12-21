var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver")
    .WithDataVolume();
var database = sqlServer.AddDatabase("vetclinic");

var api = builder.AddProject<Projects.VetClinic_WebApi>("webapi", launchProfileName: "https")
    .WithReference(database)
    .WaitFor(database)
    .WithHttpHealthCheck("/health", endpointName: "http");

builder.AddProject<Projects.VetClinic_Generator>("generator")
    .WithEnvironment("Grpc__Endpoint", api.GetEndpoint("https"))
    .WaitFor(api);

builder.AddProject<Projects.VetClinic_Client_Host>("client", launchProfileName: "http")
    .WithEnvironment("Api__Endpoint", api.GetEndpoint("http"))
    .WaitFor(api);

builder.Build().Run();
