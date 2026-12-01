using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Services.TaxBackpack;

/// <summary>
/// Result of <see cref="TaxBackpackCalculator.Calculate"/>.
/// </summary>
public sealed class TaxBackpackCalculation(DateOnly calculatedOn)
{
    /// <summary>
    /// Date used to decide which losses are expired.
    /// </summary>
    public DateOnly CalculatedOn { get; } = calculatedOn;

    /// <summary>
    /// Realized result of every sell, by trade id.
    /// </summary>
    public Dictionary<int, TradeGainResult> TradeResults { get; } = [];

    /// <summary>
    /// Every loss realized, in chronological order per platform.
    /// </summary>
    public List<LossLot> LossLots { get; } = [];

    public List<TaxBackpackWarning> Warnings { get; } = [];

    /// <summary>
    /// Losses that can still offset future gains.
    /// </summary>
    public decimal AvailableLosses => LossLots
        .Where(lot => !lot.IsExpiredOn(CalculatedOn))
        .Sum(lot => lot.RemainingAmount);

    /// <summary>
    /// Losses lost because not used within their deadline.
    /// </summary>
    public decimal ExpiredLosses => LossLots
        .Where(lot => lot.IsExpiredOn(CalculatedOn))
        .Sum(lot => lot.RemainingAmount);

    /// <summary>
    /// Losses already used to offset gains.
    /// </summary>
    public decimal OffsetLosses => LossLots.Sum(lot => lot.UsedAmount);

    /// <summary>
    /// Tax that can be saved using all the available losses.
    /// </summary>
    public decimal RecoverableTax => Math.Round(
        AvailableLosses * TaxBackpackCalculator.CapitalGainTaxRate, 2, MidpointRounding.AwayFromZero);
}

/// <summary>
/// Realized result of a sell.
/// </summary>
public sealed record TradeGainResult
{
    public required int TradeId { get; init; }

    /// <summary>
    /// Italian calendar day of the sell.
    /// </summary>
    public required DateOnly RealizedOn { get; init; }

    /// <summary>
    /// True when the position did not hold enough shares (purchase missing): the gain is unknown.
    /// </summary>
    public bool HasMissingCostBasis { get; init; }

    /// <summary>
    /// Weighted average cost of the shares sold, purchase fees included.
    /// </summary>
    public decimal? CostBasis { get; init; }

    /// <summary>
    /// Sell amount minus sell fees.
    /// </summary>
    public decimal? Proceeds { get; init; }

    /// <summary>
    /// Proceeds minus cost basis: negative for a loss.
    /// </summary>
    public decimal? Gain { get; init; }

    /// <summary>
    /// Part of the gain covered by previous losses.
    /// </summary>
    public decimal OffsetLoss { get; init; }

    /// <summary>
    /// Part of the gain subject to tax.
    /// </summary>
    public decimal TaxableGain { get; init; }
}

/// <summary>
/// A loss stored in the tax backpack. It can offset gains until <see cref="ExpiresOn"/>.
/// </summary>
public sealed class LossLot
{
    public required Platform Platform { get; init; }

    /// <summary>
    /// Sell that generated the loss.
    /// </summary>
    public required int TradeId { get; init; }

    public required string Isin { get; init; }

    public required string Name { get; init; }

    public required DateOnly RealizedOn { get; init; }

    /// <summary>
    /// Loss amount as a positive number.
    /// </summary>
    public required decimal Amount { get; init; }

    public required DateOnly ExpiresOn { get; init; }

    public decimal UsedAmount { get; set; }

    public decimal RemainingAmount => Amount - UsedAmount;

    #region IsExpiredOn
    public bool IsExpiredOn(DateOnly date)
    {
        return date > ExpiresOn;
    }
    #endregion
}

public sealed record TaxBackpackWarning(int TradeId, Platform Platform, string Isin, string Name, string Message);
