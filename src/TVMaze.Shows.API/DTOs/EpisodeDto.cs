namespace TVMaze.Shows.API.DTOs;

public class EpisodeDto
{
    public int? Season { get; set; }
    public int? Episode { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
}
