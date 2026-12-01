using System.Text;

namespace StockTrading.Tests.Importing;

/// <summary>
/// Builds Trade Republic export files for the tests, using synthetic data.
/// </summary>
internal static class TradeRepublicCsv
{
    public const string Header =
        "\"datetime\",\"date\",\"account_type\",\"category\",\"type\",\"asset_class\",\"name\",\"symbol\",\"shares\","
        + "\"price\",\"amount\",\"fee\",\"tax\",\"currency\",\"original_amount\",\"original_currency\",\"fx_rate\","
        + "\"description\",\"transaction_id\",\"counterparty_name\",\"counterparty_iban\",\"payment_reference\",\"mcc_code\"";

    #region Row
    /// <summary>
    /// Returns a CSV row. Defaults describe a valid buy of an Italian stock.
    /// </summary>
    public static string Row(
        string datetime = "2025-01-14T11:31:16.692Z",
        string category = "TRADING",
        string type = "BUY",
        string assetClass = "STOCK",
        string name = "Intesa Sanpaolo",
        string symbol = "IT0000072618",
        string shares = "18.0000000000",
        string price = "4.051500",
        string amount = "-72.93",
        string fee = "-1.00",
        string tax = "-0.07",
        string currency = "EUR",
        string description = "Buy trade IT0000072618 INTESA SANPAOLO, quantity: 18",
        string transactionId = "tx-1")
    {
        string date = datetime.Length >= 10 ? datetime[..10] : datetime;
        string[] values =
        [
            datetime, date, "DEFAULT", category, type, assetClass, name, symbol, shares,
            price, amount, fee, tax, currency, "", "", "",
            description, transactionId, "", "", "", ""
        ];

        return string.Join(",", values.Select(value => $"\"{value}\""));
    }
    #endregion

    #region ToStream
    /// <summary>
    /// Creates a file with the standard header followed by the given rows.
    /// </summary>
    public static Stream ToStream(params string[] rows)
    {
        string content = string.Join("\n", [Header, .. rows]);
        return ToRawStream(content);
    }
    #endregion

    #region ToRawStream
    public static Stream ToRawStream(string content)
    {
        return new MemoryStream(Encoding.UTF8.GetBytes(content));
    }
    #endregion
}
