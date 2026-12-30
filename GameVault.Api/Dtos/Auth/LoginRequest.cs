using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Dtos;

public class LoginRequest
{
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatório.")]
    public string Password { get; set; } = string.Empty;
}
