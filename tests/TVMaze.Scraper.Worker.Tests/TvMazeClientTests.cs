using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using Scraper.Worker;
using Scraper.Worker.Models;
using Scraper.Worker.Services;
using Shouldly;

namespace TVMaze.Scraper.Worker.Tests;

public class TvMazeClientTests
{
    private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
    private readonly Mock<ITvMazeRateLimiter> _rateLimiterMock;
    private readonly Mock<ILogger<TvMazeClient>> _loggerMock;
    private readonly TvMazeClient _client;

    public TvMazeClientTests()
    {
        _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
        _rateLimiterMock = new Mock<ITvMazeRateLimiter>();
        _loggerMock = new Mock<ILogger<TvMazeClient>>();

        var httpClient = new HttpClient(_httpMessageHandlerMock.Object)
        {
            BaseAddress = new Uri("https://api.tvmaze.com")
        };

        _client = new TvMazeClient(httpClient, _rateLimiterMock.Object, _loggerMock.Object);
    }

    [Fact]
    public void Constructor_ShouldInitializeClient()
    {
        // Assert
        _client.ShouldNotBeNull();
    }

    [Fact]
    public async Task GetShowsPageAsync_ShouldReturnEmptyList_WhenPageNotFound()
    {
        // Arrange
        var response = new HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
        
        _httpMessageHandlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        _rateLimiterMock
            .Setup(x => x.AcquireAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Mock.Of<System.Threading.RateLimiting.RateLimitLease>(l => l.IsAcquired == true));

        // Act
        var result = await _client.GetShowsPageAsync(999, CancellationToken.None);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeEmpty();
    }
}
