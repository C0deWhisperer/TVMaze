using Microsoft.Extensions.Options;
using Scraper.Worker;
using TVMaze.Scraper.Worker.Services;

namespace TVMaze.Scraper.Worker;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IScraperOrchestrator _orchestrator;
    private readonly ScraperOptions _options;

    public Worker(
        ILogger<Worker> logger,
        IScraperOrchestrator orchestrator,
        IOptions<ScraperOptions> options)
    {
        _logger = logger;
        _orchestrator = orchestrator;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("TVMaze Scraper Worker starting. EnableScheduling={EnableScheduling}, IntervalHours={IntervalHours}, BatchSize={BatchSize}",
            _options.EnableScheduling, _options.IntervalHours, _options.BatchSize);

        // Run on startup if configured
        if (_options.RunOnStartup)
        {
            await RunScraperWithErrorHandlingAsync(stoppingToken);
        }

        // Continue with scheduled scraping
        while (!stoppingToken.IsCancellationRequested && _options.EnableScheduling)
        {
            var delay = TimeSpan.FromHours(_options.IntervalHours);
            var nextRunTime = DateTime.UtcNow.Add(delay);
            _logger.LogInformation("Next scrape scheduled at {NextRunTime} (in {Hours} hours)", nextRunTime, _options.IntervalHours);
            
            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Scraper scheduling cancelled during delay");
                break;
            }
            
            if (!stoppingToken.IsCancellationRequested)
            {
                await RunScraperWithErrorHandlingAsync(stoppingToken);
            }
        }

        _logger.LogInformation("TVMaze Scraper Worker stopping");
    }

    private async Task RunScraperWithErrorHandlingAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _orchestrator.RunScraperAsync(cancellationToken);
            
            var lastScrapeTime = _orchestrator.GetLastScrapeTime();
            if (lastScrapeTime.HasValue)
            {
                _logger.LogInformation("Last successful scrape completed at {LastScrapeTime}", lastScrapeTime.Value);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Scraper execution was cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in scraper background worker. Will retry on next scheduled run.");
        }
    }
}
