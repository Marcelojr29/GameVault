namespace GameVault.Api.Dtos;

public record GameResponse(
    int Id,
    string Title,
    string Genre,
    int? ReleaseYear,
    List<PlatformResponse> Platforms);