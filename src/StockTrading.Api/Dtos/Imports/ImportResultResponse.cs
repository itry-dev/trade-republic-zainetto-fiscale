using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Dtos.Imports;

public sealed record ImportResultResponse
{
    public required int ImportBatchId { get; init; }

    public required Platform Platform { get; init; }

    public required string FileName { get; init; }

    /// <summary>
    /// New trades saved on the database.
    /// </summary>
    public required int ImportedCount { get; init; }

    /// <summary>
    /// Trades already present (from a previous import or repeated in the same file).
    /// </summary>
    public required int DuplicateCount { get; init; }

    /// <summary>
    /// Rows that are not trades.
    /// </summary>
    public required int SkippedCount { get; init; }

    public required IReadOnlyList<ImportRowErrorResponse> Errors { get; init; }
}

public sealed record ImportRowErrorResponse(int RowNumber, string Message);
