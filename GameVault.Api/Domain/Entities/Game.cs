namespace GameVault.Api.Domain.Entities;

public class Game : IEntity
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int? ReleaseYear { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Platform> Platforms { get; set; } = [];
    public List<LibraryEntry> LibraryEntries { get; set; } = [];
}