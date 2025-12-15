namespace TVMaze.Scraper.Worker.Services;

public interface IScraperOrchestrator
{
    /// <summary>
    /// Runs the scraper process
    /// </summary>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task RunScraperAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the timestamp of the last successful scrape.
    /// </summary>
    /// <returns>The timestamp of the last successful scrape, or null if no scrape has been completed.</returns>
    DateTime? GetLastScrapeTime();
}
