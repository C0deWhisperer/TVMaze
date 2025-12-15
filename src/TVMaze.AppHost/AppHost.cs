using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var azureSqlConnectionString = builder.Configuration.GetConnectionString("tvmazedb");

IResourceBuilder<IResourceWithConnectionString> scraperDatabase;

if (!string.IsNullOrEmpty(azureSqlConnectionString))
{
    scraperDatabase = builder.AddConnectionString("tvmazedb", azureSqlConnectionString);
}
else
{
    // Using local SQL Server container - default for local development with Docker
    var sql = builder.AddSqlServer("sql")
        .WithHostPort(1433)
        .WithDataVolume()
        .WithLifetime(ContainerLifetime.Persistent);
    
    scraperDatabase = sql.AddDatabase("tvmazedb");
}

// Configure Scraper Worker with database reference
var scraperWorker = builder.AddProject<Projects.TVMaze_Scraper_Worker>("scraper-worker")
    .WithReference(scraperDatabase)
    .WaitFor(scraperDatabase)
    .WithEnvironment("TvMazeApi__BaseUrl", "https://api.tvmaze.com");

// Configure Shows API with database reference
builder.AddProject<Projects.TVMaze_Shows_API>("shows-api")
    .WithHttpEndpoint(5001, name: "public")
    .WithReference(scraperDatabase)
    .WithReference(scraperWorker)
    .WaitFor(scraperDatabase)
    .WaitFor(scraperWorker);

builder.Build().Run();
