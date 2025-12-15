namespace Scraper.Worker.Services;

public interface ITvMazeScraperService
{
    /// <summary>
    /// Scrapes all shows from the TvMaze API and upserts them into the database.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task ScrapeAllShowsAsync(CancellationToken cancellationToken = default);
}
