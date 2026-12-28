using GameVault.Api.Data;
using GameVault.Api.Domain.Entities;
using GameVault.Api.Dtos;
using GameVault.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Services;

public class PlatformService(AppDbContext db) : IPlatformService
{
    public async Task<List<PlatformResponse>> GetAllAsync() => 
        await db.Platforms
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new PlatformResponse(p.Id, p.Name))
            .ToListAsync();
    
    public async Task<PlatformResponse> GetByIdAsync(int id)
    {
        var platform = await FindOrThrowAsync(id);
        return ToResponse(platform);
    }

    public async Task<PlatformResponse> CreateAsync(PlatformRequest request)
    {
        var name = request.Name.Trim();
        await EnsureNameIsUniqueAsync(name);

        var platform = new Platform { Name = name };
        db.Platforms.Add(platform);
        await db.SaveChangesAsync();

        return ToResponse(platform);
    }

    public async Task<PlatformResponse> UpdateAsync(int id, PlatformRequest request)
    {
        var platform = await FindOrThrowAsync(id);
        var name = request.Name.Trim();
        await EnsureNameIsUniqueAsync(name, ignoreId: id);

        platform.Name = name;
        await db.SaveChangesAsync();

        return ToResponse(platform);
    }

    public async Task DeleteAsync(int id)
    {
        var platform = await FindOrThrowAsync(id);

        var inUse = await db.Games.AnyAsync(g => g.Platforms.Any(p => p.Id == id))
            || await db.LibraryEntries.AnyAsync(l => l.PlatformId == id);
        if (inUse)
            throw new ConflictException("Não é possível excluir uma plataforma que está em uso.");
        
        db.Platforms.Remove(platform);
        await db.SaveChangesAsync();
    }

    private async Task<Platform> FindOrThrowAsync(int id) =>
        await db.Platforms.FirstOrDefaultAsync(p => p.Id == id)
            ?? throw new NotFoundException($"Plataforma {id} não encontrada.");
    
    private async Task EnsureNameIsUniqueAsync(string name, int? ignoreId = null)
    {
        var exists = await db.Platforms.AnyAsync(p => p.Name == name && p.Id != ignoreId);
        if (exists)
            throw new ConflictException($"Já existe uma plataforma com o nome '{name}'.");
    }

    private static PlatformResponse ToResponse(Platform p) => new(p.Id, p.Name);
}