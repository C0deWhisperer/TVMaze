using TVMaze.Shows.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Register services
builder.Services
    .AddDatabaseServices(builder)
    .AddCachingServices()
    .AddCompressionServices()
    .AddCorsConfiguration(builder.Configuration)
    .AddApiDocumentation();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure application
app.ConfigureDevelopmentFeatures()
   .ConfigureMiddleware()
   .MapApiEndpoints();

app.Run();
