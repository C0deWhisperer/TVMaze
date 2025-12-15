using Microsoft.EntityFrameworkCore;
using Scraper.Worker.Services;
using TVMaze.Data;
using TVMaze.Scraper.Worker.Services;

namespace TVMaze.Scraper.Worker.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services, IHostApplicationBuilder builder)
    {
        // Validate connection string is configured (provided by AppHost via .NET Aspire service discovery)
        var connectionString = builder.Configuration.GetConnectionString("tvmazedb")
            ?? throw new InvalidOperationException(
                "Database connection string 'tvmazedb' is not configured. " +
                "Ensure the AppHost is running and properly configured with either " +
                "a local SQL Server container or Azure SQL connection string.");

        // Configure database context with retry policy for resilience
        services.AddDbContext<TvMazeDbContext>(options =>
        {
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
                
                sqlOptions.CommandTimeout(30);
            });
        });
        
        builder.EnrichSqlServerDbContext<TvMazeDbContext>();

        // Add database health check
        services.AddHealthChecks()
            .AddDbContextCheck<TvMazeDbContext>("database");

        return services;
    }

    public static IServiceCollection AddScraperConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure scraper options
        services.Configure<ScraperOptions>(configuration.GetSection("Scraper"));

        return services;
    }

    public static IServiceCollection AddTvMazeClient(this IServiceCollection services, IConfiguration configuration)
    {
        // Register singleton rate limiter
        services.AddSingleton<ITvMazeRateLimiter, TvMazeRateLimiter>();

        // Configure TvMaze API client with base address and resiliency
        services.AddHttpClient<TvMazeClient>(client =>
        {
            var baseUrl = configuration["TvMazeApi__BaseUrl"] ?? "https://api.tvmaze.com";
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add("User-Agent", "TVMaze-Scraper/1.0");
        })
        .AddStandardResilienceHandler(); // From ServiceDefaults - includes retry with exponential backoff

        return services;
    }

    public static IServiceCollection AddScraperServices(this IServiceCollection services)
    {
        // Register scraper services
        services.AddScoped<ITvMazeScraperService, TvMazeScraperService>();
        services.AddScoped<IShowUpsertService, ShowUpsertService>();
        services.AddSingleton<IScraperOrchestrator, ScraperOrchestrator>();

        return services;
    }

    public static IServiceCollection AddWorkerService(this IServiceCollection services)
    {
        services.AddHostedService<Worker>();
        return services;
    }
}
