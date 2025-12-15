using System.ComponentModel.DataAnnotations;

namespace TVMaze.Scraper.Worker;

public class ScraperOptions
{
    public bool EnableScheduling { get; set; } = true;
    
    [Range(1, 168)] // up to one week for now
    public int IntervalHours { get; set; } = 24;

    [Range(1, 1000)]
    public int BatchSize { get; set; } = 50;
    
    public bool RunOnStartup { get; set; } = true;
}
