using Scraper.Worker.Models;

namespace Scraper.Worker.Services;

public interface IShowUpsertService
{
    /// <summary>
    /// Upserts a batch of shows and their episodes into the database.
    /// </summary>
    /// <param name="batch">The batch of shows and their episodes to upsert.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A tuple containing the number of shows and episodes upserted.</returns>
    Task<(int Shows, int Episodes)> UpsertBatchAsync(
        List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)> batch,
        CancellationToken cancellationToken = default);
}
