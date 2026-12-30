using GameVault.Api.Dtos;

namespace GameVault.Api.Services;

public interface IGameService
{
    Task<PagedResponse<GameResponse>> GetAllAsync(GameFilter filter);
    Task<GameResponse> GetByIdAsync(int id);
    Task<GameResponse> CreateAsync(GameRequest request);
    Task<GameResponse> UpdateAsync(int id, GameRequest request);
    Task DeleteAsync(int id);
}