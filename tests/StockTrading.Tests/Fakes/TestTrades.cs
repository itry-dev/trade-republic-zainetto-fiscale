using System.Globalization;
using StockTrading.Api.Data.Entities;

namespace StockTrading.Tests.Fakes;

/// <summary>
/// Builds trade entities for the tests. Fees and taxes default to zero to keep the expected values simple.
/// </summary>
internal static class TestTrades
{
    public const string DefaultIsin = "IT0000072618";

    #region Buy
    public static Trade Buy(
        int id,
        string executedAt,
        decimal quantity,
        decimal amount,
        decimal fee = 0m,
        decimal tax = 0m,
        string isin = DefaultIsin,
        Platform platform = Platform.TradeRepublic,
        GainIncomeType gainIncomeType = GainIncomeType.OtherIncome)
    {
        return _create(id, TradeSide.Buy, executedAt, quantity, amount, fee, tax, isin, platform, gainIncomeType);
    }
    #endregion

    #region Sell
    public static Trade Sell(
        int id,
        string executedAt,
        decimal quantity,
        decimal amount,
        decimal fee = 0m,
        decimal tax = 0m,
        string isin = DefaultIsin,
        Platform platform = Platform.TradeRepublic,
        GainIncomeType gainIncomeType = GainIncomeType.OtherIncome)
    {
        return _create(id, TradeSide.Sell, executedAt, quantity, amount, fee, tax, isin, platform, gainIncomeType);
    }
    #endregion

    #region ParseUtc
    /// <summary>
    /// Accepts "yyyy-MM-dd" (10:00 UTC is used) or a full ISO 8601 date-time.
    /// </summary>
    public static DateTime ParseUtc(string value)
    {
        string isoValue = value.Length == 10 ? $"{value}T10:00:00Z" : value;
        return DateTime.Parse(isoValue, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
    }
    #endregion

    #region _create
    private static Trade _create(
        int id,
        TradeSide side,
        string executedAt,
        decimal quantity,
        decimal amount,
        decimal fee,
        decimal tax,
        string isin,
        Platform platform,
        GainIncomeType gainIncomeType)
    {
        return new Trade
        {
            Id = id,
            Platform = platform,
            ExternalId = $"tx-{id}",
            ExecutedAtUtc = ParseUtc(executedAt),
            Side = side,
            AssetClass = gainIncomeType == GainIncomeType.CapitalIncome ? AssetClass.Fund : AssetClass.Stock,
            GainIncomeType = gainIncomeType,
            Isin = isin,
            Name = $"Instrument {isin}",
            Quantity = quantity,
            Price = amount / quantity,
            Amount = amount,
            Fee = fee,
            Tax = tax,
            Currency = "EUR"
        };
    }
    #endregion
}
