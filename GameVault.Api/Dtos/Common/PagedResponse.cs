namespace GameVault.Api.Dtos;

public record PagedResponse<T>(List<T> Items, int Page, int PageSize, int TotalItems)
{
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
}
