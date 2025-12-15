using Microsoft.EntityFrameworkCore;
using Scraper.Worker.Models;
using TVMaze.Data;
using TVMaze.Data.Entities;

namespace Scraper.Worker.Services;

public class ShowUpsertService : IShowUpsertService
{
    private readonly TvMazeDbContext _dbContext;
    private readonly ILogger<ShowUpsertService> _logger;

    public ShowUpsertService(TvMazeDbContext dbContext, ILogger<ShowUpsertService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<(int Shows, int Episodes)> UpsertBatchAsync(
        List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)> batch,
        CancellationToken cancellationToken = default)
    {
        var showIds = batch.Select(b => b.Show.Id).ToList();

        // Load existing shows and episodes for this batch
        var existingShows = await _dbContext.Shows
            .Where(s => showIds.Contains(s.ShowId))
            .Include(s => s.Episodes)
            .ToDictionaryAsync(s => s.ShowId, cancellationToken);

        var showCount = 0;
        var episodeCount = 0;

        foreach (var (tvMazeShow, tvMazeEpisodes) in batch)
        {
            Show show;

            if (existingShows.TryGetValue(tvMazeShow.Id, out var existingShow))
            {
                // Update existing show
                existingShow.Name = tvMazeShow.Name;
                existingShow.Summary = tvMazeShow.Summary;
                existingShow.Updated = tvMazeShow.Updated.HasValue 
                    ? DateTimeOffset.FromUnixTimeSeconds(tvMazeShow.Updated.Value).DateTime 
                    : null;

                show = existingShow;
            }
            else
            {
                // Create new show
                show = new Show
                {
                    ShowId = tvMazeShow.Id,
                    Name = tvMazeShow.Name,
                    Summary = tvMazeShow.Summary,
                    Updated = tvMazeShow.Updated.HasValue 
                        ? DateTimeOffset.FromUnixTimeSeconds(tvMazeShow.Updated.Value).DateTime 
                        : null
                };
                _dbContext.Shows.Add(show);
                showCount++;
            }

            // Upsert episodes
            var existingEpisodes = show.Episodes.ToDictionary(e => e.EpisodeId);

            foreach (var tvMazeEpisode in tvMazeEpisodes)
            {
                if (existingEpisodes.TryGetValue(tvMazeEpisode.Id, out var existingEpisode))
                {
                    // Update existing episode
                    existingEpisode.Name = tvMazeEpisode.Name;
                    existingEpisode.Season = tvMazeEpisode.Season;
                    existingEpisode.Number = tvMazeEpisode.Number;
                    existingEpisode.Summary = tvMazeEpisode.Summary;
                }
                else
                {
                    // Create new episode
                    var episode = new Episode
                    {
                        EpisodeId = tvMazeEpisode.Id,
                        ShowId = show.Id,
                        Name = tvMazeEpisode.Name,
                        Season = tvMazeEpisode.Season,
                        Number = tvMazeEpisode.Number,
                        Summary = tvMazeEpisode.Summary
                    };
                    show.Episodes.Add(episode);
                    episodeCount++;
                }
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        
        _logger.LogDebug("Upserted {ShowCount} shows and {EpisodeCount} episodes", showCount, episodeCount);
        
        return (showCount, episodeCount);
    }
}
