using GameVault.Api.Domain.Enums;

namespace GameVault.Api.Domain.Entities;

public class LibraryEntry : IEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int GameId { get; set; }
    public Game Game {get; set; } = null!;

    public int PlatformId { get; set; }
    public Platform Platform { get; set; } = null!;

    public GameStatus Status { get; set; } = GameStatus.Backlog;
    public int? Rating { get; set; }
    public decimal HoursPlayed { get; set; }
    public DateOnly? FinishedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}