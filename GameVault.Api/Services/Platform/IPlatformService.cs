using GameVault.Api.Dtos;

namespace GameVault.Api.Services;

public interface IPlatformService
{
    Task<List<PlatformResponse>> GetAllAsync();
    Task<PlatformResponse> GetByIdAsync(int id);
    Task<PlatformResponse> CreateAsync(PlatformRequest request);
    Task<PlatformResponse> UpdateAsync(int id, PlatformRequest request);
    Task DeleteAsync(int id);
}