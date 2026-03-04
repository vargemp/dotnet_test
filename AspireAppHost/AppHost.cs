var builder = DistributedApplication.CreateBuilder(args);

var messageBus = builder.AddProject<Projects.MessageBus>("message-bus");
var rabbit = builder.AddRabbitMQ("aspire-messaging");

builder.AddProject<Projects.MyApi>("api")
    .WithReference(messageBus)
    .WithReference(rabbit);

builder.AddProject<Projects.Reader>("reader")
    .WithReference(messageBus)
    .WithReference(rabbit);

builder.AddContainer(
    "MyConsoleApp",
    "localhost/consoleapp1"
);

builder.Build().Run();
