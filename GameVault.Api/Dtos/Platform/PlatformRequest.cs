using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Dtos;

public class PlatformRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 50 caracteres.")]
    public string Name { get; set; } = string.Empty;
}