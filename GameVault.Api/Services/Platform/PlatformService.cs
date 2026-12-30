using GameVault.Api.Data;
using GameVault.Api.Domain.Entities;
using GameVault.Api.Dtos;
using GameVault.Api.Exceptions;
using GameVault.Api.Extensions;
using GameVault.Api.Mappings;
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
        var platform = await FindPlatformAsync(id);
        return platform.ToResponse();
    }

    public async Task<PlatformResponse> CreateAsync(PlatformRequest request)
    {
        var name = request.Name.Trim();
        await EnsureNameIsUniqueAsync(name);

        var platform = new Platform { Name = name };
        db.Platforms.Add(platform);
        await db.SaveChangesAsync();

        return platform.ToResponse();
    }

    public async Task<PlatformResponse> UpdateAsync(int id, PlatformRequest request)
    {
        var platform = await FindPlatformAsync(id);
        var name = request.Name.Trim();
        await EnsureNameIsUniqueAsync(name, ignoreId: id);

        platform.Name = name;
        await db.SaveChangesAsync();

        return platform.ToResponse();
    }

    public async Task DeleteAsync(int id)
    {
        var platform = await FindPlatformAsync(id);

        var inUse = await db.Games.AnyAsync(g => g.Platforms.Any(p => p.Id == id))
            || await db.LibraryEntries.IgnoreQueryFilters().AnyAsync(l => l.PlatformId == id);
        if (inUse)
            throw new ConflictException("Não é possível excluir uma plataforma que está em uso.");
        
        db.Platforms.Remove(platform);
        await db.SaveChangesAsync();
    }

    private Task<Platform> FindPlatformAsync(int id) =>
        db.Platforms.FindOrThrowAsync(id, $"Plataforma {id} não encontrada.");
    
    private Task EnsureNameIsUniqueAsync(string name, int? ignoreId = null) =>
        db.Platforms.EnsureUniqueAsync(
            p => p.Name == name,
            $"Já existe uma plataforma com o nome '{name}'.",
            ignoreId);
}