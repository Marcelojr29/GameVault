using GameVault.Api.Domain.Entities;
using GameVault.Api.Dtos;

namespace GameVault.Api.Mappings;

public static class GameMappings
{
    public static GameResponse ToResponse(this Game game) => new(
        game.Id,
        game.Title,
        game.Genre,
        game.ReleaseYear,
        game.Platforms
            .OrderBy(p => p.Name)
            .Select(p => p.ToResponse())
            .ToList());
}
