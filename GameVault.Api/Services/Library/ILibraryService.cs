using GameVault.Api.Dtos;

namespace GameVault.Api.Services;

public interface ILibraryService
{
    Task<List<LibraryEntryResponse>> GetAllAsync();
    Task<LibraryEntryResponse> GetByIdAsync(int id);
    Task<LibraryEntryResponse> CreateAsync(LibraryEntryCreateRequest request);
    Task<LibraryEntryResponse> UpdateAsync(int id, LibraryEntryRequest request);
    Task DeleteAsync(int id);
}
