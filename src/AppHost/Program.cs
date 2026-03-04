var builder = DistributedApplication.CreateBuilder(args);

var adminPassword = builder.AddParameter("admin-password", secret: true);
var postgresPassword = builder.AddParameter("postgres-password", secret: true);

var postgres = builder.AddPostgres("postgres", password: postgresPassword)
    .WithPgAdmin()
    .WithDataVolume("eternalphoto-postgres-data");

var db = postgres.AddDatabase("eternalphoto");

builder.AddProject<Projects.Web>("web")
    .WithReference(db)
    .WaitFor(db)
    .WithEnvironment("ADMIN_PASSWORD", adminPassword);

builder.Build().Run();
