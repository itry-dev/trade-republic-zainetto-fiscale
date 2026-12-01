namespace StockTrading.Api.Data.Entities;

/// <summary>
/// A buy or sell of a financial instrument.
/// Quantity, price and amount are always stored as positive numbers: the direction is given by <see cref="Side"/>.
/// </summary>
public class Trade : IDbEntity
{
    public int Id { get; set; }

    public Platform Platform { get; set; }

    /// <summary>
    /// Identifier of the transaction on the source platform, used to avoid duplicated imports.
    /// </summary>
    public string ExternalId { get; set; } = string.Empty;

    public DateTime ExecutedAtUtc { get; set; }

    public TradeSide Side { get; set; }

    public AssetClass AssetClass { get; set; }

    public GainIncomeType GainIncomeType { get; set; }

    public string Isin { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }

    /// <summary>
    /// Gross value of the trade (quantity x price), without fees and taxes.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Fee charged by the platform: positive when paid, negative when refunded.
    /// </summary>
    public decimal Fee { get; set; }

    /// <summary>
    /// Taxes withheld by the platform (e.g. Italian FTT on buys, capital gain tax on sells):
    /// positive when withheld, negative when refunded.
    /// </summary>
    public decimal Tax { get; set; }

    public string Currency { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>
    /// True when the user created the trade manually or corrected it after the import.
    /// </summary>
    public bool IsManuallyEdited { get; set; }

    /// <summary>
    /// Import that created the trade; null for trades entered manually.
    /// </summary>
    public int? ImportBatchId { get; set; }

    public ImportBatch? ImportBatch { get; set; }
}
