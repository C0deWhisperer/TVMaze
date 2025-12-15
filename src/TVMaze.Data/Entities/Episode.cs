namespace TVMaze.Data.Entities;

public class Episode
{
    public Guid Id { get; set; }

    public int EpisodeId { get; set; }

    public Guid ShowId { get; set; }

    public required string Name { get; set; }

    public int? Season { get; set; }

    public int? Number { get; set; }

    public string? Summary { get; set; }
    
    // Navigation property
    public Show Show { get; set; } = null!;
}
