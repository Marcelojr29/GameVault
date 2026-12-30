using GameVault.Api.Data;
using GameVault.Api.Domain.Entities;
using GameVault.Api.Domain.Enums;
using GameVault.Api.Dtos;
using GameVault.Api.Exceptions;
using GameVault.Api.Extensions;
using GameVault.Api.Mappings;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Services;

public class LibraryService(AppDbContext db, ICurrentUserService currentUser) : ILibraryService
{
    public Task<PagedResponse<LibraryEntryResponse>> GetAllAsync(LibraryFilter filter)
    {
        var search = filter.Search?.Trim();

        return db.LibraryEntries
            .AsNoTracking()
            .Include(l => l.Game)
            .Include(l => l.Platform)
            .WhereIf(!string.IsNullOrEmpty(search), l => l.Game.Title.Contains(search!))
            .WhereIf(filter.Status is not null, l => l.Status == filter.Status)
            .WhereIf(filter.PlatformId is not null, l => l.PlatformId == filter.PlatformId)
            .WhereIf(filter.MinRating is not null, l => l.Rating >= filter.MinRating)
            .OrderBy(l => l.Game.Title)
            .ThenBy(l => l.Id)
            .ToPagedResponseAsync(filter, l => l.ToResponse());
    }

    public async Task<LibraryStatsResponse> GetStatsAsync()
    {
        var groups = await db.LibraryEntries
            .GroupBy(l => l.Status)
            .Select(g => new
            {
                Status = g.Key,
                Count = g.Count(),
                Hours = g.Sum(l => l.HoursPlayed)
            })
            .ToListAsync();
        
        var firstDayOfYear = new DateOnly(DateTime.Now.Year, 1, 1);
        var finishedThisYear = await db.LibraryEntries
            .CountAsync(l => l.FinishedAt >= firstDayOfYear);
        
        var averageRating = await db.LibraryEntries.AverageAsync(l => l.Rating);

        int CountOf(GameStatus status) =>
            groups.FirstOrDefault(g => g.Status == status)?.Count ?? 0;
        
        return new LibraryStatsResponse(
            groups.Sum(g => g.Count),
            CountOf(GameStatus.Backlog),
            CountOf(GameStatus.Playing),
            CountOf(GameStatus.Finished),
            CountOf(GameStatus.Dropped),
            finishedThisYear,
            groups.Sum(g => g.Hours),
            averageRating is null ? null : Math.Round(averageRating.Value, 1));
    }

    public async Task<LibraryEntryResponse> GetByIdAsync(int id)
    {
        var entry = await FindEntryAsync(id);
        return entry.ToResponse();
    }

    public async Task<LibraryEntryResponse> CreateAsync(LibraryEntryCreateRequest request)
    {
        var game = await db.Games
            .Include(g => g.Platforms)
            .FirstOrDefaultAsync(g => g.Id == request.GameId)
            ?? throw new BusinessRuleException("O jogo informado não existe.");
        
        var platform = game.Platforms.FirstOrDefault(p => p.Id == request.PlatformId)
            ?? throw new BusinessRuleException("O jogo não está disponível na plataforma informada.");
        
        await db.LibraryEntries.EnsureUniqueAsync(
            l => l.GameId == game.Id && l.PlatformId == platform.Id,
            $"'{game.Title}' já está na biblioteca para {platform.Name}.");
        
        var entry = new LibraryEntry { UserId = currentUser.UserId, Game = game, Platform = platform };
        ApplyProgress(entry, request);

        db.LibraryEntries.Add(entry);
        await db.SaveChangesAsync();

        return entry.ToResponse();
    }

    public async Task<LibraryEntryResponse> UpdateAsync(int id, LibraryEntryRequest request)
    {
        var entry = await FindEntryAsync(id);
        ApplyProgress(entry, request);
        await db.SaveChangesAsync();

        return entry.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        var entry = await FindEntryAsync(id);

        db.LibraryEntries.Remove(entry);
        await db.SaveChangesAsync();
    }

    private Task<LibraryEntry> FindEntryAsync(int id) =>
        db.LibraryEntries
            .Include(l => l.Game)
            .Include(l => l.Platform)
            .FindOrThrowAsync(id, $"Item {id} não encontrado na biblioteca");
    
    private static void ApplyProgress(LibraryEntry entry, LibraryEntryRequest request)
    {
        var status = request.Status!.Value;
        var today = DateOnly.FromDateTime(DateTime.Now);
    
        if (status == GameStatus.Backlog && request.Rating is not null)
            throw new BusinessRuleException("Só é possível dar nota depois de começar a jogar.");
        
        if (status != GameStatus.Finished && request.FinishedAt is not null)
            throw new BusinessRuleException("A data de conclusão só pode ser informada em jogos zerados");
        
        if (request.FinishedAt > today)
            throw new BusinessRuleException("A data de conclusão não pode estar no futuro.");
        
        entry.Status = status;
        entry.Rating = request.Rating;
        entry.HoursPlayed = Math.Round(request.HoursPlayed, 1);
        entry.FinishedAt = status == GameStatus.Finished
            ? request.FinishedAt ?? entry.FinishedAt ?? today
            : null;
    }
}
