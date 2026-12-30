namespace GameVault.Api.Dtos;

public record LibraryStatsResponse(
    int Total,
    int Backlog,
    int Playing,
    int Finished,
    int Dropped,
    int FinishedThisYear,
    decimal TotalHours,
    double? AverageRating);
