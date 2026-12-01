using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Data.Repositories;

/// <summary>
/// Criteria to search trades. Null values are ignored.
/// </summary>
public sealed record TradeFilter
{
    /// <summary>
    /// Free text searched in name, ISIN, description and external id.
    /// </summary>
    public string? Search { get; init; }

    public Platform? Platform { get; init; }

    public TradeSide? Side { get; init; }

    public AssetClass? AssetClass { get; init; }

    public GainIncomeType? GainIncomeType { get; init; }

    public string? Isin { get; init; }

    /// <summary>
    /// Inclusive lower bound.
    /// </summary>
    public DateTime? FromUtc { get; init; }

    /// <summary>
    /// Exclusive upper bound.
    /// </summary>
    public DateTime? ToUtcExclusive { get; init; }
}
