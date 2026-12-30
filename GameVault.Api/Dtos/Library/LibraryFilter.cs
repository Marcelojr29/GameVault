using System.ComponentModel.DataAnnotations;
using GameVault.Api.Domain.Enums;

namespace GameVault.Api.Dtos;

public class LibraryFilter : PagedRequest
{
    public string? Search { get; set; }
    public GameStatus? Status { get; set; }
    public int? PlatformId { get; set; }

    [Range(1, 10, ErrorMessage = "A nota mínima deve estar entre 1 e 10.")]
    public int? MinRating { get; set; }
}
