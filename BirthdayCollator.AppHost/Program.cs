var builder = DistributedApplication.CreateBuilder(args);

var server = builder.AddDotnetProject(
                        "server",
                        "../BirthdayCollator.Server/BirthdayCollator.Server.csproj")
                    .WithExternalHttpEndpoints();

builder.AddViteApp("frontend", "../BirthdayCollator.Client")
       .WithReference(server)
       .WithExternalHttpEndpoints();

builder.Build().Run();