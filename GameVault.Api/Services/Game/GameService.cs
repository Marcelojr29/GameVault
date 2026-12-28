using GameVault.Api.Data;
using GameVault.Api.Domain.Entities;
using GameVault.Api.Dtos;
using GameVault.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Services;

public class GameService(AppDbContext db) : IGameService
{
    public async Task<List<GameResponse>> GetAllAsync()
    {
        var games = await db.Games
            .AsNoTracking()
            .Include(g => g.Platforms)
            .OrderBy(g => g.Title)
            .ToListAsync();
        
        return games.Select(ToResponse).ToList();
    }

    public async Task<GameResponse> GetByIdAsync(int id)
    {
        var game = await FindOrThrowAsync(id);
        return ToResponse(game);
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

        return ToResponse(game);
    }

    public async Task<GameResponse> UpdateAsync(int id, GameRequest request)
    {
        var game = await FindOrThrowAsync(id);
        var title = request.Title.Trim();
        await EnsureTitleIsUniqueAsync(title, ignoreId: id);

        var platforms = await GetPlatformsAsync(request.PlatformIds);
        var newIds = platforms.Select(p => p.Id).ToList();

        var removesUsedPlatform = await db.LibraryEntries
            .AnyAsync(l => l.GameId == id && !newIds.Contains(l.PlatformId));
        if (removesUsedPlatform) throw new ConflictException("Não é possível remover uma plataforma em que o jogo está na biblioteca.");

        game.Title = title;
        game.Genre = request.Genre.Trim();
        game.ReleaseYear = request.ReleaseYear;
        game.Platforms.Clear();
        game.Platforms.AddRange(platforms);
        await db.SaveChangesAsync();

        return ToResponse(game);
    }

    public async Task DeleteAsync(int id)
    {
        var game = await FindOrThrowAsync(id);

        var inLibrary = await db.LibraryEntries.AnyAsync(l => l.GameId == id);
        if (inLibrary) throw new ConflictException("Não é possível excluir um jogo que está na biblioteca.");

        db.Games.Remove(game);
        await db.SaveChangesAsync();
    }

    private async Task<Game> FindOrThrowAsync(int id) =>
        await db.Games
            .Include(g => g.Platforms)
            .FirstOrDefaultAsync(g => g.Id == id)
            ?? throw new NotFoundException($"Jogo {id} não encontrado.");
    
    private async Task EnsureTitleIsUniqueAsync(string title, int? ignoreId = null)
    {
        var exists = await db.Games.AnyAsync(g => g.Title == title && g.Id != ignoreId);
        if (exists) throw new ConflictException($"Já existe um jogo com o título '{title}'.");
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

    private static GameResponse ToResponse(Game g) => new(
        g.Id,
        g.Title,
        g.Genre,
        g.ReleaseYear,
        g.Platforms
            .OrderBy(p => p.Name)
            .Select(p => new PlatformResponse(p.Id, p.Name))
            .ToList());
}
