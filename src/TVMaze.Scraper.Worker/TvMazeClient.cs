using System.Text.Json;
using Scraper.Worker.Models;
using Scraper.Worker.Services;

namespace TVMaze.Scraper.Worker;

public class TvMazeClient
{
    private readonly HttpClient _httpClient;
    private readonly ITvMazeRateLimiter _rateLimiter;
    private readonly ILogger<TvMazeClient> _logger;
    private static readonly JsonSerializerOptions serializerOptions = new() { PropertyNameCaseInsensitive = true };

    public TvMazeClient(HttpClient httpClient, ITvMazeRateLimiter rateLimiter, ILogger<TvMazeClient> logger)
    {
        _httpClient = httpClient;
        _rateLimiter = rateLimiter;
        _logger = logger;
    }

    public async Task<List<TvMazeShow>?> GetShowsPageAsync(int page, CancellationToken cancellationToken = default)
    {
        using var lease = await _rateLimiter.AcquireAsync(1, cancellationToken);
        
        if (!lease.IsAcquired)
        {
            _logger.LogWarning("Failed to acquire rate limiter lease for page {Page}", page);
            
            throw new InvalidOperationException("Rate limiter queue is full");
        }

        try
        {
            var response = await _httpClient.GetAsync($"/shows?page={page}", cancellationToken);
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogInformation("Page {Page} returned 404 - end of pagination", page);
                
                return Enumerable.Empty<TvMazeShow>().ToList(); // End of pagination
            }

            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var shows = JsonSerializer.Deserialize<List<TvMazeShow>>(content, serializerOptions);

            _logger.LogDebug("Retrieved {Count} shows from page {Page}", shows?.Count ?? 0, page);
            
            return shows;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error fetching page {Page}", page);
            
            throw;
        }
    }

    public async Task<List<TvMazeEpisode>?> GetShowEpisodesAsync(int showId, CancellationToken cancellationToken = default)
    {
        using var lease = await _rateLimiter.AcquireAsync(1, cancellationToken);
        
        if (!lease.IsAcquired)
        {
            _logger.LogWarning("Failed to acquire rate limiter lease for show {ShowId}", showId);
            
            throw new InvalidOperationException("Rate limiter queue is full");
        }

        try
        {
            var response = await _httpClient.GetAsync($"/shows/{showId}/episodes", cancellationToken);
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("Show {ShowId} not found", showId);
                return Enumerable.Empty<TvMazeEpisode>().ToList();
            }

            response.EnsureSuccessStatusCode();
            
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var episodes = JsonSerializer.Deserialize<List<TvMazeEpisode>>(content, serializerOptions);

            _logger.LogDebug("Retrieved {Count} episodes for show {ShowId}", episodes?.Count ?? 0, showId);
            
            return episodes;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error fetching episodes for show {ShowId}", showId);
            
            throw;
        }
    }
}
