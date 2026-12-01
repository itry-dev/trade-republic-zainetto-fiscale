using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Dtos.Trades;

public sealed record TradeResponse
{
    public required int Id { get; init; }

    public required Platform Platform { get; init; }

    public required string ExternalId { get; init; }

    public required DateTime ExecutedAtUtc { get; init; }

    public required TradeSide Side { get; init; }

    public required AssetClass AssetClass { get; init; }

    public required GainIncomeType GainIncomeType { get; init; }

    public required string Isin { get; init; }

    public required string Name { get; init; }

    public required decimal Quantity { get; init; }

    public required decimal Price { get; init; }

    public required decimal Amount { get; init; }

    public required decimal Fee { get; init; }

    public required decimal Tax { get; init; }

    public required string Currency { get; init; }

    public string? Description { get; init; }

    public required bool IsManuallyEdited { get; init; }

    /// <summary>
    /// Null when the trade was entered manually.
    /// </summary>
    public int? ImportBatchId { get; init; }

    /// <summary>
    /// Realized gain (negative for a loss); null for buys and when the cost basis is unknown.
    /// </summary>
    public decimal? RealizedGain { get; init; }

    /// <summary>
    /// Part of the gain covered by losses in the tax backpack.
    /// </summary>
    public decimal? OffsetLoss { get; init; }

    /// <summary>
    /// True for sells whose purchase is missing.
    /// </summary>
    public bool HasMissingCostBasis { get; init; }
}
