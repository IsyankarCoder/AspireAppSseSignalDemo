using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<SseSignalRApiDemo>("api");

builder.Build().Run();
