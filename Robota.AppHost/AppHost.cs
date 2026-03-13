var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Robota_Api>("robota-api");

builder.AddProject<Projects.Robota_Mobile>("robota-mobile");

builder.Build().Run();
