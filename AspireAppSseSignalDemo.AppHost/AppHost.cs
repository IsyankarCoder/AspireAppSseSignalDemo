using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var api = builder.AddProject<Projects.SseSignalRApiDemo>("api");

/*builder.AddProject<Projects.AngularDemoForSseAndSignalr>("web")
    .WithReference(api);*/

builder.AddNpmApp("angular-frontend", "../AngularDemoForSseAndSignalr")
    .WithReference(api) //Connects the UI to the API for service discovery
    .WithHttpEndpoint(env: "PORT") //Tells Aspire to manage the dev server port
    .WithExternalHttpEndpoints()
    .PublishAsDockerFile(); //Optional : prepares for containerized deployment 

builder.Build().Run();
