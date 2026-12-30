using GameVault.Api.Domain.Entities;
using GameVault.Api.Dtos;

namespace GameVault.Api.Mappings;

public static class LibraryEntryMappings
{
    public static LibraryEntryResponse ToResponse(this LibraryEntry entry) => new(
        entry.Id,
        entry.GameId,
        entry.Game.Title,
        entry.Platform.ToResponse(),
        entry.Status,
        entry.Rating,
        entry.HoursPlayed,
        entry.FinishedAt);
}
