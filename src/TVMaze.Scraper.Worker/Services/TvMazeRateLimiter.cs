using System.Threading.RateLimiting;

namespace Scraper.Worker.Services;

public interface ITvMazeRateLimiter
{
    ValueTask<RateLimitLease> AcquireAsync(int permitCount = 1, CancellationToken cancellationToken = default);
}

public class TvMazeRateLimiter : ITvMazeRateLimiter, IDisposable
{
    private readonly RateLimiter _rateLimiter;

    public TvMazeRateLimiter()
    {
        // TVMaze rate limit: 20 requests per 10 seconds
        _rateLimiter = new SlidingWindowRateLimiter(new SlidingWindowRateLimiterOptions
        {
            PermitLimit = 20,
            Window = TimeSpan.FromSeconds(10),
            SegmentsPerWindow = 2,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 100
        });
    }

    public ValueTask<RateLimitLease> AcquireAsync(int permitCount = 1, CancellationToken cancellationToken = default)
    {
        return _rateLimiter.AcquireAsync(permitCount, cancellationToken);
    }

    public void Dispose()
    {
        _rateLimiter?.Dispose();
    }
}
