using TVMaze.Scraper.Worker.Extensions;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

// Register services
builder.Services
    .AddDatabaseServices(builder)
    .AddScraperConfiguration(builder.Configuration)
    .AddTvMazeClient(builder.Configuration)
    .AddScraperServices()
    .AddWorkerService();

var host = builder.Build();
host.Run();
