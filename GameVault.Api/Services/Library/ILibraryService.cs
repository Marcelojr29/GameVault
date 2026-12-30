using GameVault.Api.Dtos;

namespace GameVault.Api.Services;

public interface ILibraryService
{
    Task<PagedResponse<LibraryEntryResponse>> GetAllAsync(LibraryFilter filter);
    Task<LibraryStatsResponse> GetStatsAsync();
    Task<LibraryEntryResponse> GetByIdAsync(int id);
    Task<LibraryEntryResponse> CreateAsync(LibraryEntryCreateRequest request);
    Task<LibraryEntryResponse> UpdateAsync(int id, LibraryEntryRequest request);
    Task DeleteAsync(int id);
}
