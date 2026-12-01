using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Importing;

/// <summary>
/// Platform independent representation of a trade read from an import file.
/// Quantity, price and amount are always positive: the direction is given by <see cref="Side"/>.
/// Fee and tax are positive when paid, negative when refunded.
/// </summary>
public sealed record ParsedTrade
{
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
}
