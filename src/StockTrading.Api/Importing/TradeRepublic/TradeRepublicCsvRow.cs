using CsvHelper.Configuration.Attributes;

namespace StockTrading.Api.Importing.TradeRepublic;

/// <summary>
/// Raw row of the Trade Republic transaction export.
/// Values are kept as text: they are converted only for trade rows, so a bad value in a non-trade row does not block the import.
/// </summary>
public sealed class TradeRepublicCsvRow
{
    [Name("datetime")]
    public string DateTime { get; set; } = string.Empty;

    [Name("category")]
    public string Category { get; set; } = string.Empty;

    [Name("type")]
    public string Type { get; set; } = string.Empty;

    [Name("asset_class")]
    public string AssetClass { get; set; } = string.Empty;

    [Name("name")]
    public string Name { get; set; } = string.Empty;

    [Name("symbol")]
    public string Symbol { get; set; } = string.Empty;

    [Name("shares")]
    public string Shares { get; set; } = string.Empty;

    [Name("price")]
    public string Price { get; set; } = string.Empty;

    [Name("amount")]
    public string Amount { get; set; } = string.Empty;

    [Name("fee")]
    public string Fee { get; set; } = string.Empty;

    [Name("tax")]
    public string Tax { get; set; } = string.Empty;

    [Name("currency")]
    public string Currency { get; set; } = string.Empty;

    [Name("description")]
    public string Description { get; set; } = string.Empty;

    [Name("transaction_id")]
    public string TransactionId { get; set; } = string.Empty;
}
