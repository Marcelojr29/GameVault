using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Dtos;

public class GameRequest
{
    [Required(ErrorMessage = "O título é obrigatório")]
    [StringLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "O gênero é obrigatório")]
    [StringLength(50, ErrorMessage = "O gênero deve ter no máximo 50 caracteres")]
    public string Genre { get; set; } = string.Empty;

    [Range(1950, 2100, ErrorMessage = "O ano de lançamento deve estar entre 1950 e 2100.")]
    public int? ReleaseYear { get; set; }

    [Required(ErrorMessage = "Informe as plataformas")]
    [MinLength(1, ErrorMessage = "Infome pelo menos uma plataforma")]
    public List<int> PlatformIds { get; set;} = [];
}