using Microsoft.EntityFrameworkCore;
using TVMaze.Data;
using TVMaze.Shows.API.DTOs;

namespace TVMaze.Shows.API.Endpoints;

internal static class ShowEndpoints
{
    public static IEndpointRouteBuilder MapShowEndpoints(this IEndpointRouteBuilder endpoints)
    {
        // GET /api/shows/search?q={query}
        endpoints.MapGet("/api/shows/search", async (string? q, TvMazeDbContext db, CancellationToken cancellationToken) =>
        {
            var query = db.Shows.AsNoTracking();

            // Filter by search query if provided
            if (!string.IsNullOrWhiteSpace(q))
            {
                query = query.Where(s => EF.Functions.Like(s.Name, $"%{q}%"));
            }

            var shows = await query
                .Select(s => new ShowListDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Summary = s.Summary
                })
                .ToListAsync(cancellationToken);

            return Results.Ok(shows);
        })
        .WithName("SearchShows")
        .WithSummary("Search for TV shows")
        .WithDescription("Search for TV shows by name or part of its name")
        .CacheOutput()
        .Produces<ShowListDto>()
        .Produces(StatusCodes.Status404NotFound);

        // GET /api/shows/{id}/episodes
        endpoints.MapGet("/api/shows/{id}/episodes", async (Guid id, TvMazeDbContext db, CancellationToken cancellationToken) =>
        {
            var show = await db.Shows
                .AsNoTracking()
                .Include(s => s.Episodes)
                .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

            if (show is null)
            {
                return Results.NotFound(new { message = $"Show with ID {id} not found" });
            }

            var result = show.Episodes
                .OrderBy(e => e.Season)
                .ThenBy(e => e.Number)
                .Select(e => new EpisodeDto
                {
                    Season = e.Season,
                    Episode = e.Number,
                    Title = e.Name,
                    Summary = e.Summary
                })
                .ToList();

            return Results.Ok(result);
        })
        .WithName("GetShowEpisodes")
        .WithSummary("Get show with all episodes")
        .WithDescription("Retrieve a specific show with all its episodes by show id")
        .CacheOutput()
        .Produces<ShowListDto>()
        .Produces(StatusCodes.Status404NotFound);

        return endpoints;
    }
}
