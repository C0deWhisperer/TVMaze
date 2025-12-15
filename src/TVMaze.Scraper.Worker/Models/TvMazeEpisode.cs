namespace Scraper.Worker.Models;

public class TvMazeEpisode
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int? Season { get; set; }

    public int? Number { get; set; }
    
    public string? Summary { get; set; }
}
