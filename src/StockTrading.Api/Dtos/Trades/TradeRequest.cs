using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Dtos.Trades;

/// <summary>
/// Values to create or correct a trade. Validated by the trade service.
/// </summary>
public sealed record TradeRequest
{
    public Platform Platform { get; init; }

    public DateTime ExecutedAtUtc { get; init; }

    public TradeSide Side { get; init; }

    public AssetClass AssetClass { get; init; }

    public GainIncomeType GainIncomeType { get; init; }

    public string Isin { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public decimal Quantity { get; init; }

    public decimal Price { get; init; }

    public decimal Amount { get; init; }

    public decimal Fee { get; init; }

    public decimal Tax { get; init; }

    public string Currency { get; init; } = string.Empty;

    public string? Description { get; init; }
}
