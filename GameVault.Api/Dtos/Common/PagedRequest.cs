using System.ComponentModel.DataAnnotations;

namespace GameVault.Api.Dtos;

public class PagedRequest
{
    [Range(1, 100000, ErrorMessage = "A página deve estar entre 1 e 100000.")]
    public int Page { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "O tamanho da página deve estar entre 1 e 100.")]
    public int PageSize { get; set; } = 10;
}
