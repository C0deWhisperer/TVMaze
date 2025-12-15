# TVMaze Show Tracker

A distributed .NET application built with .NET Aspire that scrapes and stores TV show information from the TVMaze API + also providing a REST API for querying show and episode data.

##  Architecture Overview

The solution consists of three main components:

- **Shows API** - REST API for querying TV show and episode data
- **Scraper Worker** - Background service that continuously fetches data from TVMaze API
- **App Host** - .NET Aspire orchestration for local development and deployment

## Key Flows

### Data Scraping Flow

The Scraper Worker continuously fetches TV show data from the TVMaze API and stores it in the database.

### API Query Flow

Clients can query the Shows API to retrieve show and episode information.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) or [Podman Desktop](https://podman-desktop.io/)
- SQL Server (provided via Docker container)

### Running the Application

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd TVMaze
   ```

2. **Run with .NET Aspire**
   ```bash
   cd src/TVMaze.AppHost
   dotnet run
   ```

3. **Access the application**
   - Aspire Dashboard: `http://localhost:<port>` (or check console output)
   - Shows API: `http://localhost:5001`
   - API Documentation: `http://localhost:5001/swagger`

## API Endpoints

### Search Shows
```http
GET /api/shows/search?q={query}
```
Returns a list of shows matching the search query (or all shows if no query provided).

**Response:**
```json
[
  {
    "id": "guid",
    "showId": 1,
    "name": "Breaking Bad",
    "summary": "A high school chemistry teacher..."
  }
]
```

### Get Show Episodes
```http
GET /api/shows/{id}/episodes
```
Returns all episodes for a specific show, grouped by season.

**Response:**
```json
[
  {
    "season": 1,
    "episodes": [
      {
        "id": "guid",
        "episodeId": 1,
        "title": "Pilot",
        "season": 1,
        "episodeNumber": 1,
        "summary": "Walter White..."
      }
    ]
  }
]
```

## Configuration

### Scraper Worker Configuration

Configure scraping behavior in `appsettings.json`:

```json
{
  "ScraperOptions": {
    "IntervalMinutes": 60,
    "BatchSize": 50,
    "MaxDegreeOfParallelism": 5
  },
  "TvMazeApi": {
    "BaseUrl": "https://api.tvmaze.com",
    "RateLimitPerSecond": 20
  }
}
```

### Database Configuration

The application uses SQL Server with Entity Framework Core. Migrations are applied automatically on startup.

**Connection String** (managed by Aspire):
```
Server=localhost,1433;Database=tvmazedb;User Id=sa;Password=<generated>;Encrypt=True;TrustServerCertificate=True;
```

## Testing

Run all tests:
```bash
dotnet test
```

Run specific test project:
```bash
dotnet test tests/TVMaze.Scraper.Worker.Tests
```

## Technology Stack

- **.NET 10** - Latest .NET framework
- **.NET Aspire 13.0** - Cloud-native application orchestration
- **Entity Framework Core 10.0** - ORM for database access
- **SQL Server** - Relational database
- **Minimal APIs** - Lightweight API endpoints
- **Shouldly** - Fluent assertion library for testing
- **xUnit** - Unit testing framework
- **Moq** - Mocking framework

## Features

- **Rate Limiting** - Respects TVMaze API rate limits (20 requests per 10 seconds)
- **Output Caching** - 5-minute cache for API responses
- **Response Compression** - Gzip compression for API responses
- **Health Checks** - Database connectivity health checks
- **OpenAPI/Swagger** - Interactive API documentation
- **Resilience** - Built-in retry policies and error handling
- **Background Processing** - Continuous data synchronization
- **CORS Support** - Configurable cross-origin resource sharing
