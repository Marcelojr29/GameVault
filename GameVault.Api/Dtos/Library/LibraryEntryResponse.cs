using GameVault.Api.Domain.Enums;

namespace GameVault.Api.Dtos;

public record LibraryEntryResponse(
    int Id,
    int GameId,
    string GameTitle,
    PlatformResponse Platform,
    GameStatus Status,
    int? Rating,
    decimal HoursPlayed,
    DateOnly? FinishedAt);
