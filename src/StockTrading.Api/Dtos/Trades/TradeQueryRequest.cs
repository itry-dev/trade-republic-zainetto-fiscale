using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Dtos.Trades;

/// <summary>
/// Query string of the trade list. Every filter is optional.
/// </summary>
public sealed class TradeQueryRequest
{
    public const int DefaultPageSize = 50;

    /// <summary>
    /// Free text searched in name, ISIN, description and external id.
    /// </summary>
    public string? Search { get; set; }

    public Platform? Platform { get; set; }

    public TradeSide? Side { get; set; }

    public AssetClass? AssetClass { get; set; }

    public GainIncomeType? GainIncomeType { get; set; }

    public string? Isin { get; set; }

    /// <summary>
    /// First Italian day included.
    /// </summary>
    public DateOnly? From { get; set; }

    /// <summary>
    /// Last Italian day included.
    /// </summary>
    public DateOnly? To { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = DefaultPageSize;
}
