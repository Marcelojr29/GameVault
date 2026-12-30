using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Dtos;

public class LibraryEntryCreateRequest : LibraryEntryRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Informe o jogo.")]
    public int GameId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe a plataforma.")]
    public int PlatformId { get; set; }
}
