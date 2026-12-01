namespace StockTrading.Api.Importing;

/// <summary>
/// Outcome of parsing an import file.
/// </summary>
public sealed class ImportParseResult
{
    /// <summary>
    /// Rows recognised as buy/sell trades.
    /// </summary>
    public List<ParsedTrade> Trades { get; } = [];

    /// <summary>
    /// Valid rows that are not trades (card payments, transfers, dividends...).
    /// </summary>
    public int SkippedRowCount { get; set; }

    /// <summary>
    /// Trade rows that could not be read.
    /// </summary>
    public List<ImportRowError> Errors { get; } = [];
}

/// <param name="RowNumber">1-based row number in the file, header included.</param>
public sealed record ImportRowError(int RowNumber, string Message);
