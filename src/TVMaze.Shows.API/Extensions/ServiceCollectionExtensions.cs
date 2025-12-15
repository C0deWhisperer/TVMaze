using Microsoft.EntityFrameworkCore;
using TVMaze.Data;

namespace TVMaze.Shows.API.Extensions;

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
            options.UseSqlServer(connectionString));
        
        builder.EnrichSqlServerDbContext<TvMazeDbContext>();

        // Add database health check
        services.AddHealthChecks()
            .AddDbContextCheck<TvMazeDbContext>("database");

        return services;
    }

    public static IServiceCollection AddCachingServices(this IServiceCollection services)
    {
        // Add output caching
        services.AddOutputCache(options =>
            options.AddBasePolicy(policy => policy.Expire(TimeSpan.FromMinutes(5))));

        return services;
    }

    public static IServiceCollection AddCompressionServices(this IServiceCollection services)
    {
        // Add response compression
        services.AddResponseCompression(options =>
            options.EnableForHttps = true);

        return services;
    }

    public static IServiceCollection AddCorsConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        // Add CORS
        services.AddCors(options =>
            options.AddDefaultPolicy(policy =>
                policy.WithOrigins(configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
                    .AllowAnyMethod()
                    .AllowAnyHeader()));

        return services;
    }

    public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi();
        return services;
    }
}
