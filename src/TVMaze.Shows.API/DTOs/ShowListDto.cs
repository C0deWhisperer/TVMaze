namespace TVMaze.Shows.API.DTOs;

public class ShowListDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Summary { get; set; }
}
