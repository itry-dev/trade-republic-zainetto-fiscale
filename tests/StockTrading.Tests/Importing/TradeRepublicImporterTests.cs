using StockTrading.Api.Data.Entities;
using StockTrading.Api.Importing;
using StockTrading.Api.Importing.TradeRepublic;

namespace StockTrading.Tests.Importing;

public class TradeRepublicImporterTests
{
    private readonly TradeRepublicImporter _importer = new();

    [Fact]
    public async Task ParseAsync_BuyRow_MapsAllFields()
    {
        await using Stream file = TradeRepublicCsv.ToStream(TradeRepublicCsv.Row(transactionId: "buy-1"));

        ImportParseResult result = await _importer.ParseAsync(file);

        ParsedTrade trade = Assert.Single(result.Trades);
        Assert.Equal("buy-1", trade.ExternalId);
        Assert.Equal(new DateTime(2025, 1, 14, 11, 31, 16, 692, DateTimeKind.Utc), trade.ExecutedAtUtc);
        Assert.Equal(DateTimeKind.Utc, trade.ExecutedAtUtc.Kind);
        Assert.Equal(TradeSide.Buy, trade.Side);
        Assert.Equal(AssetClass.Stock, trade.AssetClass);
        Assert.Equal(GainIncomeType.OtherIncome, trade.GainIncomeType);
        Assert.Equal("IT0000072618", trade.Isin);
        Assert.Equal("Intesa Sanpaolo", trade.Name);
        Assert.Equal(18m, trade.Quantity);
        Assert.Equal(4.0515m, trade.Price);
        Assert.Equal(72.93m, trade.Amount);
        Assert.Equal(1m, trade.Fee);
        Assert.Equal(0.07m, trade.Tax);
        Assert.Equal("EUR", trade.Currency);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task ParseAsync_SellRow_StoresPositiveQuantityAndAmount()
    {
        string sellRow = TradeRepublicCsv.Row(
            type: "SELL",
            shares: "-20.0000000000",
            price: "50.8800000000",
            amount: "1017.60",
            fee: "-1.00",
            tax: "-11.72");
        await using Stream file = TradeRepublicCsv.ToStream(sellRow);

        ImportParseResult result = await _importer.ParseAsync(file);

        ParsedTrade trade = Assert.Single(result.Trades);
        Assert.Equal(TradeSide.Sell, trade.Side);
        Assert.Equal(20m, trade.Quantity);
        Assert.Equal(1017.60m, trade.Amount);
        Assert.Equal(1m, trade.Fee);
        Assert.Equal(11.72m, trade.Tax);
    }

    [Fact]
    public async Task ParseAsync_RefundedTax_IsNegative()
    {
        await using Stream file = TradeRepublicCsv.ToStream(TradeRepublicCsv.Row(type: "SELL", tax: "2.50"));

        ImportParseResult result = await _importer.ParseAsync(file);

        Assert.Equal(-2.50m, Assert.Single(result.Trades).Tax);
    }

    [Fact]
    public async Task ParseAsync_EmptyFeeAndTax_AreZero()
    {
        await using Stream file = TradeRepublicCsv.ToStream(TradeRepublicCsv.Row(fee: "", tax: ""));

        ImportParseResult result = await _importer.ParseAsync(file);

        ParsedTrade trade = Assert.Single(result.Trades);
        Assert.Equal(0m, trade.Fee);
        Assert.Equal(0m, trade.Tax);
    }

    [Fact]
    public async Task ParseAsync_NonTradeRows_AreSkipped()
    {
        await using Stream file = TradeRepublicCsv.ToStream(
            TradeRepublicCsv.Row(category: "CASH", type: "CARD_TRANSACTION", assetClass: "", symbol: "", shares: "", price: ""),
            TradeRepublicCsv.Row(category: "CASH", type: "DIVIDEND", transactionId: "tx-2"),
            TradeRepublicCsv.Row(category: "DELIVERY", type: "MIGRATION", transactionId: "tx-3"),
            TradeRepublicCsv.Row(transactionId: "tx-4"));

        ImportParseResult result = await _importer.ParseAsync(file);

        Assert.Equal("tx-4", Assert.Single(result.Trades).ExternalId);
        Assert.Equal(3, result.SkippedRowCount);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task ParseAsync_InvalidNumberInTradeRow_ReportsErrorAndKeepsOtherRows()
    {
        await using Stream file = TradeRepublicCsv.ToStream(
            TradeRepublicCsv.Row(shares: "abc", transactionId: "bad"),
            TradeRepublicCsv.Row(transactionId: "good"));

        ImportParseResult result = await _importer.ParseAsync(file);

        Assert.Equal("good", Assert.Single(result.Trades).ExternalId);
        ImportRowError error = Assert.Single(result.Errors);
        Assert.Equal(2, error.RowNumber);
        Assert.Contains("shares", error.Message);
    }

    [Fact]
    public async Task ParseAsync_ZeroShares_ReportsError()
    {
        await using Stream file = TradeRepublicCsv.ToStream(TradeRepublicCsv.Row(shares: "0"));

        ImportParseResult result = await _importer.ParseAsync(file);

        Assert.Empty(result.Trades);
        Assert.Single(result.Errors);
    }

    [Fact]
    public async Task ParseAsync_InvalidValueInNonTradeRow_IsIgnored()
    {
        await using Stream file = TradeRepublicCsv.ToStream(
            TradeRepublicCsv.Row(category: "CASH", type: "INTEREST_PAYMENT", amount: "not-a-number"));

        ImportParseResult result = await _importer.ParseAsync(file);

        Assert.Equal(1, result.SkippedRowCount);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task ParseAsync_FundWithEtpDescription_IsOtherIncome()
    {
        string etcRow = TradeRepublicCsv.Row(
            assetClass: "FUND",
            name: "Copper 3x Lev USD (Acc)",
            description: "Buy trade IE00B8JVMZ80 WITR MU.AS.I.COPP.ETP2062, quantity: 10");
        await using Stream file = TradeRepublicCsv.ToStream(etcRow);

        ImportParseResult result = await _importer.ParseAsync(file);

        ParsedTrade trade = Assert.Single(result.Trades);
        Assert.Equal(AssetClass.Fund, trade.AssetClass);
        Assert.Equal(GainIncomeType.OtherIncome, trade.GainIncomeType);
    }

    [Fact]
    public async Task ParseAsync_SemicolonSeparatedFile_ThrowsImportFormatException()
    {
        string content = "datetime;date;category;type\n2025-01-14T11:31:16.692Z;14/01/2025;TRADING;BUY";
        await using Stream file = TradeRepublicCsv.ToRawStream(content);

        ImportFormatException exception = await Assert.ThrowsAsync<ImportFormatException>(() => _importer.ParseAsync(file));

        Assert.Contains("Missing columns", exception.Message);
    }

    [Fact]
    public async Task ParseAsync_EmptyFile_ThrowsImportFormatException()
    {
        await using Stream file = TradeRepublicCsv.ToRawStream(string.Empty);

        await Assert.ThrowsAsync<ImportFormatException>(() => _importer.ParseAsync(file));
    }
}
