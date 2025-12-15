using Microsoft.Extensions.Options;
using Scraper.Worker;
using Scraper.Worker.Services;

namespace TVMaze.Scraper.Worker.Services;

public class ScraperOrchestrator : IScraperOrchestrator
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ScraperOrchestrator> _logger;
    private readonly ScraperOptions _options;
    private DateTime? _lastScrapeTime;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public ScraperOrchestrator(
        IServiceProvider serviceProvider,
        ILogger<ScraperOrchestrator> logger,
        IOptions<ScraperOptions> options)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _options = options.Value;
    }

    public DateTime? GetLastScrapeTime() => _lastScrapeTime;

    public async Task RunScraperAsync(CancellationToken cancellationToken = default)
    {
        // Ensure only one scrape runs at a time
        if (!await _semaphore.WaitAsync(0, cancellationToken))
        {
            _logger.LogWarning("Scraper is already running. Skipping this execution.");
            return;
        }

        try
        {
            _logger.LogInformation("Starting scraper orchestration at {StartTime}", DateTime.UtcNow);

            using var scope = _serviceProvider.CreateScope();
            var scraperService = scope.ServiceProvider.GetRequiredService<ITvMazeScraperService>();

            await scraperService.ScrapeAllShowsAsync(cancellationToken);

            _lastScrapeTime = DateTime.UtcNow;
            _logger.LogInformation("Scraper orchestration completed successfully at {CompletedTime}", _lastScrapeTime);
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Scraper orchestration was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in scraper orchestration");
            throw;
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
