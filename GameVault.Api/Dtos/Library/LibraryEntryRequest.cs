using System.ComponentModel.DataAnnotations;
using GameVault.Api.Domain.Enums;

namespace GameVault.Api.Dtos;

public class LibraryEntryRequest
{
    [Required(ErrorMessage = "O status é obrigatório.")]
    [EnumDataType(typeof(GameStatus), ErrorMessage = "Status inválido.")]
    public GameStatus? Status { get; set; }

    [Range(1, 10, ErrorMessage = "A nota deve estar entre 1 e 10.")]
    public int? Rating { get; set; }

    [Range(0.0, 100000.0, ErrorMessage = "As horas jogadas devem estar entre 0 e 100000.")]
    public decimal HoursPlayed { get; set; }

    public DateOnly? FinishedAt { get; set; }
}
