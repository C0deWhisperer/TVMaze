using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Scraper.Worker.Models;
using Scraper.Worker.Services;
using Shouldly;
using TVMaze.Data;
using TVMaze.Data.Entities;

namespace TVMaze.Scraper.Worker.Tests;

public class ShowUpsertServiceTests : IAsyncLifetime
{
    private readonly TvMazeDbContext _dbContext;
    private readonly Mock<ILogger<ShowUpsertService>> _loggerMock;
    private readonly ShowUpsertService _service;

    public ShowUpsertServiceTests()
    {
        var options = new DbContextOptionsBuilder<TvMazeDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new TvMazeDbContext(options);
        _loggerMock = new Mock<ILogger<ShowUpsertService>>();
        _service = new ShowUpsertService(_dbContext, _loggerMock.Object);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        await _dbContext.DisposeAsync();
    }

    [Fact]
    public async Task UpsertBatchAsync_ShouldInsertNewShows()
    {
        // Arrange
        var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>
        {
            (
                new TvMazeShow { Id = 1, Name = "Test Show", Summary = "Test Summary" },
                new List<TvMazeEpisode>
                {
                    new() { Id = 1, Name = "Episode 1", Season = 1, Number = 1 }
                }
            )
        };

        // Act
        var result = await _service.UpsertBatchAsync(batch, CancellationToken.None);

        // Assert
        result.Shows.ShouldBe(1);
        result.Episodes.ShouldBe(1);

        var show = await _dbContext.Shows.Include(s => s.Episodes).FirstOrDefaultAsync();

        show.ShouldNotBeNull();
        show.Name.ShouldBe("Test Show");
        show.Episodes.Count.ShouldBe(1);
    }

    [Fact]
    public async Task UpsertBatchAsync_ShouldUpdateExistingShows()
    {
        // Arrange
        var existingShow = new Show
        {
            ShowId = 1,
            Name = "Old Name",
            Summary = "Old Summary"
        };
        _dbContext.Shows.Add(existingShow);
        await _dbContext.SaveChangesAsync();

        var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>
        {
            (
                new TvMazeShow { Id = 1, Name = "New Name", Summary = "New Summary" },
                new List<TvMazeEpisode>()
            )
        };

        // Act
        var result = await _service.UpsertBatchAsync(batch, CancellationToken.None);

        // Assert
        result.Shows.ShouldBe(0); // No new shows, just updated
        
        var show = await _dbContext.Shows.FirstOrDefaultAsync();

        show.ShouldNotBeNull();
        show.Name.ShouldBe("New Name");
        show.Summary.ShouldBe("New Summary");
    }

    [Fact]
    public async Task UpsertBatchAsync_ShouldHandleEmptyBatch()
    {
        // Arrange
        var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>();

        // Act
        var result = await _service.UpsertBatchAsync(batch, CancellationToken.None);

        // Assert
        result.Shows.ShouldBe(0);
        result.Episodes.ShouldBe(0);
    }

    [Fact]
    public async Task UpsertBatchAsync_ShouldHandleShowWithNoEpisodes()
    {
        // Arrange
        var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>
        {
            (
                new TvMazeShow { Id = 1, Name = "Show Without Episodes", Summary = "Test" },
                new List<TvMazeEpisode>()
            )
        };

        // Act
        var result = await _service.UpsertBatchAsync(batch, CancellationToken.None);

        // Assert
        result.Shows.ShouldBe(1);
        result.Episodes.ShouldBe(0);

        var show = await _dbContext.Shows.Include(s => s.Episodes).FirstOrDefaultAsync();
        show.ShouldNotBeNull();
        show.Episodes.ShouldBeEmpty();
    }

    [Fact]
    public async Task UpsertBatchAsync_ShouldUpdateExistingEpisodes()
    {
        // Arrange
        var existingShow = new Show
        {
            ShowId = 1,
            Name = "Test Show",
            Summary = "Test",
            Episodes = new List<Episode>
            {
                new() { EpisodeId = 1, Name = "Old Episode Name", Season = 1, Number = 1, Summary = "Old Summary" }
            }
        };
        _dbContext.Shows.Add(existingShow);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>
        {
            (
                new TvMazeShow { Id = 1, Name = "Test Show", Summary = "Test" },
                new List<TvMazeEpisode>
                {
                    new() { Id = 1, Name = "Updated Episode Name", Season = 1, Number = 1, Summary = "Updated Summary" }
                }
            )
        };

        // Act
        var result = await _service.UpsertBatchAsync(batch, CancellationToken.None);

        // Assert
        result.Shows.ShouldBe(0); // Existing show updated
        result.Episodes.ShouldBe(0); // Existing episode updated

        var show = await _dbContext.Shows.Include(s => s.Episodes).FirstOrDefaultAsync();
        show.ShouldNotBeNull();
        show.Episodes.Count.ShouldBe(1);
        var episode = show.Episodes.First();
        episode.Name.ShouldBe("Updated Episode Name");
        episode.Summary.ShouldBe("Updated Summary");
    }

    [Fact]
    public async Task UpsertBatchAsync_ShouldHandleMultipleShows()
    {
        // Arrange
        var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>
        {
            (
                new TvMazeShow { Id = 1, Name = "Show 1", Summary = "Summary 1" },
                new List<TvMazeEpisode> { new() { Id = 1, Name = "Episode 1", Season = 1, Number = 1 } }
            ),
            (
                new TvMazeShow { Id = 2, Name = "Show 2", Summary = "Summary 2" },
                new List<TvMazeEpisode> { new() { Id = 2, Name = "Episode 2", Season = 1, Number = 1 } }
            ),
            (
                new TvMazeShow { Id = 3, Name = "Show 3", Summary = "Summary 3" },
                new List<TvMazeEpisode> { new() { Id = 3, Name = "Episode 3", Season = 1, Number = 1 } }
            )
        };

        // Act
        var result = await _service.UpsertBatchAsync(batch, CancellationToken.None);

        // Assert
        result.Shows.ShouldBe(3);
        result.Episodes.ShouldBe(3);

        var shows = await _dbContext.Shows.Include(s => s.Episodes).ToListAsync();
        shows.Count.ShouldBe(3);
        shows.All(s => s.Episodes.Count == 1).ShouldBeTrue();
    }

    [Fact]
    public async Task UpsertBatchAsync_ShouldHandleNullSummaries()
    {
        // Arrange
        var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>
        {
            (
                new TvMazeShow { Id = 1, Name = "Show With Null Summary", Summary = null },
                new List<TvMazeEpisode>
                {
                    new() { Id = 1, Name = "Episode", Season = 1, Number = 1, Summary = null }
                }
            )
        };

        // Act
        var result = await _service.UpsertBatchAsync(batch, CancellationToken.None);

        // Assert
        result.Shows.ShouldBe(1);
        result.Episodes.ShouldBe(1);

        var show = await _dbContext.Shows.Include(s => s.Episodes).FirstOrDefaultAsync();
        show.ShouldNotBeNull();
        show.Summary.ShouldBeNull();
        show.Episodes.First().Summary.ShouldBeNull();
    }

    [Fact]
    public async Task UpsertBatchAsync_ShouldHandleUpdatedTimestamp()
    {
        // Arrange
        var timestamp = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>
        {
            (
                new TvMazeShow { Id = 1, Name = "Show With Timestamp", Summary = "Test", Updated = timestamp },
                new List<TvMazeEpisode>()
            )
        };

        // Act
        var result = await _service.UpsertBatchAsync(batch, CancellationToken.None);

        // Assert
        result.Shows.ShouldBe(1);

        var show = await _dbContext.Shows.FirstOrDefaultAsync();
        show.ShouldNotBeNull();
        show.Updated.ShouldNotBeNull();
        show.Updated.Value.ShouldBeInRange(
            DateTimeOffset.FromUnixTimeSeconds(timestamp).DateTime.AddSeconds(-1),
            DateTimeOffset.FromUnixTimeSeconds(timestamp).DateTime.AddSeconds(1));
    }

    [Fact]
    public async Task UpsertBatchAsync_ShouldAddNewEpisodesToExistingShow()
    {
        // Arrange
        var existingShow = new Show
        {
            ShowId = 1,
            Name = "Test Show",
            Summary = "Test",
            Episodes = new List<Episode>
            {
                new() { EpisodeId = 1, Name = "Episode 1", Season = 1, Number = 1 }
            }
        };
        _dbContext.Shows.Add(existingShow);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var batch = new List<(TvMazeShow Show, List<TvMazeEpisode> Episodes)>
        {
            (
                new TvMazeShow { Id = 1, Name = "Test Show", Summary = "Test" },
                new List<TvMazeEpisode>
                {
                    new() { Id = 1, Name = "Episode 1", Season = 1, Number = 1 },
                    new() { Id = 2, Name = "Episode 2", Season = 1, Number = 2 }
                }
            )
        };

        // Act
        var result = await _service.UpsertBatchAsync(batch, CancellationToken.None);

        // Assert
        result.Shows.ShouldBe(0);
        result.Episodes.ShouldBe(1); // One new episode

        var show = await _dbContext.Shows.Include(s => s.Episodes).FirstOrDefaultAsync();
        show.ShouldNotBeNull();
        show.Episodes.Count.ShouldBe(2);
    }
}
