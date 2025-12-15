using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scraper.Worker;
using Scraper.Worker.Models;
using Scraper.Worker.Services;
using TVMaze.Data;

namespace TVMaze.Scraper.Worker.Services;

public class TvMazeScraperService : ITvMazeScraperService
{
    private readonly TvMazeClient _client;
    private readonly TvMazeDbContext _dbContext;
    private readonly IShowUpsertService _upsertService;
    private readonly ILogger<TvMazeScraperService> _logger;
    private readonly ScraperOptions _options;

    public TvMazeScraperService(
        TvMazeClient client,
        TvMazeDbContext dbContext,
        IShowUpsertService upsertService,
        ILogger<TvMazeScraperService> logger,
        IOptions<ScraperOptions> options)
    {
        _client = client;
        _dbContext = dbContext;
        _upsertService = upsertService;
        _logger = logger;
        _options = options.Value;
    }

    public async Task ScrapeAllShowsAsync(CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;
        _logger.LogInformation("Starting TVMaze scraping at {StartTime}", startTime);

        try
        {
            // Ensure database is created and migrations are applied
            await _dbContext.Database.MigrateAsync(cancellationToken);

            var totalShows = 0;
            var totalEpisodes = 0;
            var page = 0;
            var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>();

            while (!cancellationToken.IsCancellationRequested)
            {
                // Fetch shows page
                var shows = await _client.GetShowsPageAsync(page, cancellationToken);

                if (shows is null || shows.Count == 0)
                {
                    _logger.LogInformation("Reached end of pagination at page {Page}", page);
                    break;
                }

                // Fetch episodes for each show in this page
                foreach (var show in shows)
                {
                    var episodes = await _client.GetShowEpisodesAsync(show.Id, cancellationToken);
                    if (episodes is not null)
                    {
                        batch.Add((show, episodes));
                    }

                    // Process batch when it reaches the configured size
                    if (batch.Count >= _options.BatchSize)
                    {
                        var batchResult = await _upsertService.UpsertBatchAsync(batch, cancellationToken);
                        totalShows += batchResult.Shows;
                        totalEpisodes += batchResult.Episodes;
                        
                        _logger.LogInformation("Progress: {TotalShows} shows, {TotalEpisodes} episodes",
                            totalShows, totalEpisodes);
                        
                        batch.Clear();
                    }
                }

                page++;
                _logger.LogDebug("Completed page {Page}", page);
            }

            // Process remaining items in final batch
            if (batch.Count > 0)
            {
                var batchResult = await _upsertService.UpsertBatchAsync(batch, cancellationToken);
                totalShows += batchResult.Shows;
                totalEpisodes += batchResult.Episodes;
            }

            var duration = DateTime.UtcNow - startTime;
            _logger.LogInformation(
                "Scraping completed. Total: {TotalShows} shows, {TotalEpisodes} episodes. Duration: {Duration}",
                totalShows, totalEpisodes, duration);
        }
        catch (Exception ex)
        {
            var duration = DateTime.UtcNow - startTime;
            _logger.LogError(ex, "Scraping failed after {Duration}. Check logs for details.", duration);
            throw;
        }
    }
}
