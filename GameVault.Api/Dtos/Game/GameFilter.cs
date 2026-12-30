namespace GameVault.Api.Dtos;

public class GameFilter : PagedRequest
{
    public string? Search { get; set; }
    public string? Genre { get; set; }
    public int? PlatformId { get; set; }
}
