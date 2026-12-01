namespace StockTrading.Api.Data.Entities;

/// <summary>
/// A single CSV upload: keeps track of which file produced which trades.
/// </summary>
public class ImportBatch : IDbEntity
{
    public int Id { get; set; }

    public Platform Platform { get; set; }

    public string FileName { get; set; } = string.Empty;

    public DateTime ImportedAtUtc { get; set; }

    public int ImportedCount { get; set; }

    public int DuplicateCount { get; set; }

    public int SkippedCount { get; set; }

    public int ErrorCount { get; set; }

    public List<Trade> Trades { get; set; } = [];
}
