using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using TVMaze.Data;
using TVMaze.Shows.API.Endpoints;

namespace TVMaze.Shows.API.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication ConfigureMiddleware(this WebApplication app)
    {
        // Global exception handler
        app.UseExceptionHandler(exceptionHandlerApp =>
        {
            exceptionHandlerApp.Run(async context =>
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/problem+json";

                var exceptionHandlerFeature = context.Features.Get<IExceptionHandlerFeature>();
                var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                
                if (exceptionHandlerFeature?.Error is not null)
                {
                    logger.LogError(exceptionHandlerFeature.Error, "Unhandled exception occurred");
                }

                await context.Response.WriteAsJsonAsync(new
                {
                    type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                    title = "An error occurred while processing your request",
                    status = StatusCodes.Status500InternalServerError,
                    traceId = context.TraceIdentifier
                });
            });
        });

        app.UseHttpsRedirection();
        app.UseResponseCompression();
        app.UseCors();
        app.UseOutputCache();

        return app;
    }

    public static WebApplication ConfigureDevelopmentFeatures(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            // Apply EF Migrations
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<TvMazeDbContext>();
            dbContext.Database.Migrate();

            app.MapOpenApi();
            app.MapGet("/", () => Results.Redirect("/openapi/v1.json")).ExcludeFromDescription();
        }

        return app;
    }

    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        app.MapShowEndpoints();
        return app;
    }
}
