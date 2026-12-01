using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Dtos.TaxBackpack;

public sealed record TaxBackpackResponse
{
    /// <summary>
    /// Platform the summary refers to; null for all platforms.
    /// </summary>
    public Platform? Platform { get; init; }

    public required DateOnly CalculatedOn { get; init; }

    public required decimal TaxRate { get; init; }

    /// <summary>
    /// Sum of the realized gains.
    /// </summary>
    public required decimal TotalGains { get; init; }

    /// <summary>
    /// Sum of the realized losses, as a positive number.
    /// </summary>
    public required decimal TotalLosses { get; init; }

    public required decimal NetRealizedGain { get; init; }

    /// <summary>
    /// Losses already used to offset gains.
    /// </summary>
    public required decimal OffsetLosses { get; init; }

    /// <summary>
    /// Losses that can still offset future gains.
    /// </summary>
    public required decimal AvailableLosses { get; init; }

    /// <summary>
    /// Losses not used within their deadline.
    /// </summary>
    public required decimal ExpiredLosses { get; init; }

    /// <summary>
    /// Tax that can be saved with the available losses.
    /// </summary>
    public required decimal RecoverableTax { get; init; }

    public required IReadOnlyList<YearSummaryResponse> Years { get; init; }

    public required IReadOnlyList<LossLotResponse> LossLots { get; init; }

    public required IReadOnlyList<TaxBackpackWarningResponse> Warnings { get; init; }
}

public sealed record YearSummaryResponse(int Year, decimal Gains, decimal Losses, decimal NetGain, decimal TaxableGains);

public sealed record LossLotResponse(
    Platform Platform,
    int TradeId,
    string Isin,
    string Name,
    DateOnly RealizedOn,
    decimal Amount,
    decimal UsedAmount,
    decimal RemainingAmount,
    DateOnly ExpiresOn,
    bool IsExpired);

public sealed record TaxBackpackWarningResponse(int TradeId, Platform Platform, string Isin, string Name, string Message);
