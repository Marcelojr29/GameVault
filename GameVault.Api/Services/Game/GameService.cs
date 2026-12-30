using GameVault.Api.Data;
using GameVault.Api.Domain.Entities;
using GameVault.Api.Dtos;
using GameVault.Api.Exceptions;
using GameVault.Api.Extensions;
using GameVault.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Services;

public class GameService(AppDbContext db) : IGameService
{
    public Task<PagedResponse<GameResponse>> GetAllAsync(GameFilter filter)
    {
        var search = filter.Search?.Trim();
        var genre = filter.Genre?.Trim();

        return db.Games
            .AsNoTracking()
            .Include(g => g.Platforms)
            .WhereIf(!string.IsNullOrEmpty(search), g => g.Title.Contains(search!))
            .WhereIf(!string.IsNullOrEmpty(genre), g => g.Genre == genre)
            .WhereIf(filter.PlatformId is not null, g => g.Platforms.Any(p => p.Id == filter.PlatformId))
            .OrderBy(g => g.Title)
            .ToPagedResponseAsync(filter, g => g.ToResponse());
    }

    public async Task<GameResponse> GetByIdAsync(int id)
    {
        var game = await FindGameAsync(id);
        return game.ToResponse();
    }

    public async Task<GameResponse> CreateAsync(GameRequest request)
    {
        var title = request.Title.Trim();
        await EnsureTitleIsUniqueAsync(title);

        var game = new Game
        {
            Title = title,
            Genre = request.Genre.Trim(),
            ReleaseYear = request.ReleaseYear,
            Platforms = await GetPlatformsAsync(request.PlatformIds)
        };
        db.Games.Add(game);
        await db.SaveChangesAsync();

        return game.ToResponse();
    }

    public async Task<GameResponse> UpdateAsync(int id, GameRequest request)
    {
        var game = await FindGameAsync(id);
        var title = request.Title.Trim();
        await EnsureTitleIsUniqueAsync(title, ignoreId: id);

        var platforms = await GetPlatformsAsync(request.PlatformIds);
        var newIds = platforms.Select(p => p.Id).ToList();

        var removesUsedPlatform = await db.LibraryEntries
            .IgnoreQueryFilters()
            .AnyAsync(l => l.GameId == id && !newIds.Contains(l.PlatformId));
        if (removesUsedPlatform) throw new ConflictException("Não é possível remover uma plataforma em que o jogo está na biblioteca.");

        game.Title = title;
        game.Genre = request.Genre.Trim();
        game.ReleaseYear = request.ReleaseYear;
        game.Platforms.Clear();
        game.Platforms.AddRange(platforms);
        await db.SaveChangesAsync();

        return game.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        var game = await FindGameAsync(id);

        var inLibrary = await db.LibraryEntries
            .IgnoreQueryFilters()
            .AnyAsync(l => l.GameId == id);
        if (inLibrary) throw new ConflictException("Não é possível excluir um jogo que está na biblioteca.");

        db.Games.Remove(game);
        await db.SaveChangesAsync();
    }
    
    private async Task<List<Platform>> GetPlatformsAsync(List<int> ids)
    {
        var distinctIds = ids.Distinct().ToList();
        var platforms = await db.Platforms
            .Where(p => distinctIds.Contains(p.Id))
            .ToListAsync();
        
        if (platforms.Count != distinctIds.Count)
            throw new BusinessRuleException("Uma ou mais plataformas informadas não existem.");

        return platforms;
    }

    private Task<Game> FindGameAsync(int id) =>
        db.Games
            .Include(g => g.Platforms)
            .FindOrThrowAsync(id, $"Jogo {id} não encontrado");
    
    private Task EnsureTitleIsUniqueAsync(string title, int? ignoreId = null) =>
        db.Games.EnsureUniqueAsync(
            g => g.Title == title,
            $"Já existe um jogo com o título '{title}'.",
            ignoreId);
}
