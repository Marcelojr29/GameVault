using GameVault.Api.Dtos;

namespace GameVault.Api.Services;

public interface IGameService
{
    Task<List<GameResponse>> GetAllAsync();
    Task<GameResponse> GetByIdAsync(int id);
    Task<GameResponse> CreateAsync(GameRequest request);
    Task<GameResponse> UpdateAsync(int id, GameRequest request);
    Task DeleteAsync(int id);
}