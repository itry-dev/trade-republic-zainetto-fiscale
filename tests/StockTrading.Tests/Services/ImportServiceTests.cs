using StockTrading.Api.Data.Entities;
using StockTrading.Api.Dtos.Imports;
using StockTrading.Api.Importing;
using StockTrading.Api.Services;
using StockTrading.Tests.Fakes;

namespace StockTrading.Tests.Services;

public class ImportServiceTests
{
    private static readonly DateTimeOffset _now = new(2026, 11, 20, 10, 0, 0, TimeSpan.Zero);

    private readonly FakeTradeRepository _tradeRepository = new();
    private readonly FakeImportBatchRepository _importBatchRepository = new();

    [Fact]
    public async Task ImportAsync_NewTrades_AreSavedInABatch()
    {
        ImportParseResult parseResult = new();
        parseResult.Trades.Add(_parsedTrade("tx-1"));
        parseResult.Trades.Add(_parsedTrade("tx-2"));
        ImportService service = _createService(parseResult);

        ImportResultResponse response = await service.ImportAsync(_request());

        ImportBatch batch = Assert.Single(_importBatchRepository.Items);
        Assert.Equal(1, _importBatchRepository.SaveChangesCount);
        Assert.Equal(2, batch.Trades.Count);
        Assert.Equal(_now.UtcDateTime, batch.ImportedAtUtc);
        Assert.Equal("export.csv", batch.FileName);
        Assert.All(batch.Trades, trade => Assert.Equal(Platform.TradeRepublic, trade.Platform));
        Assert.All(batch.Trades, trade => Assert.False(trade.IsManuallyEdited));
        Assert.Equal(batch.Id, response.ImportBatchId);
        Assert.Equal(2, response.ImportedCount);
        Assert.Equal(0, response.DuplicateCount);
    }

    [Fact]
    public async Task ImportAsync_TradeAlreadyOnDatabase_IsCountedAsDuplicate()
    {
        _tradeRepository.Items.Add(new Trade { Platform = Platform.TradeRepublic, ExternalId = "tx-1" });
        ImportParseResult parseResult = new();
        parseResult.Trades.Add(_parsedTrade("tx-1"));
        parseResult.Trades.Add(_parsedTrade("tx-2"));
        ImportService service = _createService(parseResult);

        ImportResultResponse response = await service.ImportAsync(_request());

        Assert.Equal(1, response.ImportedCount);
        Assert.Equal(1, response.DuplicateCount);
        Assert.Equal("tx-2", Assert.Single(_importBatchRepository.Items[0].Trades).ExternalId);
    }

    [Fact]
    public async Task ImportAsync_TradeRepeatedInSameFile_IsImportedOnce()
    {
        ImportParseResult parseResult = new();
        parseResult.Trades.Add(_parsedTrade("tx-1"));
        parseResult.Trades.Add(_parsedTrade("tx-1"));
        ImportService service = _createService(parseResult);

        ImportResultResponse response = await service.ImportAsync(_request());

        Assert.Equal(1, response.ImportedCount);
        Assert.Equal(1, response.DuplicateCount);
    }

    [Fact]
    public async Task ImportAsync_ReportsSkippedRowsAndErrors()
    {
        ImportParseResult parseResult = new() { SkippedRowCount = 7 };
        parseResult.Errors.Add(new ImportRowError(5, "Field 'shares' is required."));
        ImportService service = _createService(parseResult);

        ImportResultResponse response = await service.ImportAsync(_request());

        Assert.Equal(7, response.SkippedCount);
        ImportRowErrorResponse error = Assert.Single(response.Errors);
        Assert.Equal(5, error.RowNumber);
        Assert.Equal(1, _importBatchRepository.Items[0].ErrorCount);
    }

    [Fact]
    public void GetSupportedPlatforms_ReturnsRegisteredImporters()
    {
        ImportService service = _createService(new ImportParseResult());

        PlatformResponse platform = Assert.Single(service.GetSupportedPlatforms());

        Assert.Equal(Platform.TradeRepublic, platform.Platform);
    }

    #region _createService
    private ImportService _createService(ImportParseResult parseResult)
    {
        TransactionImporterFactory factory = new([new FakeTransactionImporter(parseResult)]);
        return new ImportService(factory, _tradeRepository, _importBatchRepository, new FixedTimeProvider(_now));
    }
    #endregion

    #region _request
    private static ImportRequest _request()
    {
        return new ImportRequest(Platform.TradeRepublic, "export.csv", Stream.Null);
    }
    #endregion

    #region _parsedTrade
    private static ParsedTrade _parsedTrade(string externalId)
    {
        return new ParsedTrade
        {
            ExternalId = externalId,
            ExecutedAtUtc = new DateTime(2025, 1, 14, 11, 31, 16, DateTimeKind.Utc),
            Side = TradeSide.Buy,
            AssetClass = AssetClass.Stock,
            GainIncomeType = GainIncomeType.OtherIncome,
            Isin = "IT0000072618",
            Name = "Intesa Sanpaolo",
            Quantity = 18m,
            Price = 4.0515m,
            Amount = 72.93m,
            Fee = 1m,
            Tax = 0.07m,
            Currency = "EUR"
        };
    }
    #endregion
}
