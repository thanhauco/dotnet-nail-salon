var builder = DistributedApplication.CreateBuilder(args);

// Add PostgreSQL database
var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin()
    .AddDatabase("nailsalondb");

// Add RabbitMQ for messaging
var messaging = builder.AddRabbitMQ("messaging")
    .WithManagementPlugin();

// Add Redis for caching
var redis = builder.AddRedis("redis");

// Add API Service
var apiService = builder.AddProject<Projects.NailSalonManager_ApiService>("apiservice")
    .WithReference(postgres)
    .WithReference(messaging)
    .WithReference(redis);

// Add Web Frontend
builder.AddProject<Projects.NailSalonManager_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService);

builder.Build().Run();
