namespace Scraper.Worker.Models;

public class TvMazeShow
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Summary { get; set; }
    
    public int? Updated { get; set; }
}
