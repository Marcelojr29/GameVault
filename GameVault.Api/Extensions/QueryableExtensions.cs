using System.Linq.Expressions;
using GameVault.Api.Domain.Entities;
using GameVault.Api.Exceptions;
using GameVault.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Extensions;

public static class QueryableExtensions
{
    public static async Task<T> FindOrThrowAsync<T>(
        this IQueryable<T> query, int id, string notFoundMessage)
        where T : class, IEntity =>
        await query.FirstOrDefaultAsync(e => e.Id == id)
            ?? throw new NotFoundException(notFoundMessage);
    
    public static async Task EnsureUniqueAsync<T>(
        this IQueryable<T> query,
        Expression<Func<T, bool>> predicate,
        string conflictMessage,
        int? ignoreId = null)
        where T : class, IEntity
    {
        var exists = await query.Where(predicate).AnyAsync(e => e.Id != ignoreId);
        if (exists) throw new ConflictException(conflictMessage);
    }

    public static IQueryable<T> WhereIf<T>(
        this IQueryable<T> query, bool condition, Expression<Func<T, bool>> predicate) => 
            condition ? query.Where(predicate) : query;
    
    public static async Task<PagedResponse<TResponse>> ToPagedResponseAsync<T, TResponse>(
        this IQueryable<T> query, PagedRequest request, Func<T, TResponse> map)
    {
        var totalItems = await query.CountAsync();
        var items = await query
            .Skip((request.Page -1 ) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();
        
        return new PagedResponse<TResponse>(
            items.Select(map).ToList(), request.Page, request.PageSize, totalItems);
    }
}
