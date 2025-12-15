namespace TVMaze.Data.Entities;

public class Show
{
    public Guid Id { get; set; }

    public int ShowId { get; set; }

    public required string Name { get; set; }
    
    public string? Summary { get; set; }
    
    public DateTime? Updated { get; set; }
    
    // Navigation property
    public ICollection<Episode> Episodes { get; set; } = [];
}
