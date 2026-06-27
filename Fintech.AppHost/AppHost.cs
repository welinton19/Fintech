var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Fintech>("fintech");

builder.Build().Run();
