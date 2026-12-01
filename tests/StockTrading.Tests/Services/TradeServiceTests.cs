using StockTrading.Api.Data.Entities;
using StockTrading.Api.Dtos.Common;
using StockTrading.Api.Dtos.Trades;
using StockTrading.Api.Exceptions;
using StockTrading.Api.Services;
using StockTrading.Api.Services.TaxBackpack;
using StockTrading.Tests.Fakes;

namespace StockTrading.Tests.Services;

public class TradeServiceTests
{
    private readonly FakeTradeRepository _tradeRepository = new();
    private readonly TradeService _service;

    public TradeServiceTests()
    {
        FixedTimeProvider timeProvider = new(new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero));
        TaxBackpackService taxBackpackService = new(_tradeRepository, new TaxBackpackCalculator(), timeProvider);
        _service = new TradeService(_tradeRepository, taxBackpackService);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_SavesManualTrade()
    {
        TradeRequest request = _validRequest() with { Isin = " it0000072618 ", Currency = "eur" };

        TradeResponse response = await _service.CreateAsync(request);

        Trade saved = Assert.Single(_tradeRepository.Items);
        Assert.Equal(saved.Id, response.Id);
        Assert.StartsWith("manual-", saved.ExternalId);
        Assert.Null(saved.ImportBatchId);
        Assert.True(saved.IsManuallyEdited);
        Assert.Equal("IT0000072618", saved.Isin);
        Assert.Equal("EUR", saved.Currency);
        Assert.Equal(DateTimeKind.Utc, saved.ExecutedAtUtc.Kind);
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ThrowsWithErrorsPerField()
    {
        TradeRequest request = _validRequest() with { Quantity = 0m, Isin = "ABC", Side = default, Currency = "" };

        RequestValidationException exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => _service.CreateAsync(request));

        Assert.Contains("quantity", exception.Errors.Keys);
        Assert.Contains("isin", exception.Errors.Keys);
        Assert.Contains("side", exception.Errors.Keys);
        Assert.Contains("currency", exception.Errors.Keys);
        Assert.Empty(_tradeRepository.Items);
    }

    [Fact]
    public async Task UpdateAsync_ExistingTrade_AppliesValuesAndMarksAsEdited()
    {
        Trade imported = TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 100m);
        imported.ImportBatchId = 7;
        _tradeRepository.Items.Add(imported);
        TradeRequest request = _validRequest() with { Quantity = 12m, Amount = 120m };

        TradeResponse response = await _service.UpdateAsync(1, request);

        Assert.Equal(12m, imported.Quantity);
        Assert.Equal(120m, imported.Amount);
        Assert.True(imported.IsManuallyEdited);
        Assert.Equal("tx-1", imported.ExternalId);
        Assert.Equal(7, response.ImportBatchId);
    }

    [Fact]
    public async Task UpdateAsync_UnknownTrade_ThrowsNotFound()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(99, _validRequest()));
    }

    [Fact]
    public async Task DeleteAsync_ExistingTrade_RemovesIt()
    {
        _tradeRepository.Items.Add(TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 100m));

        await _service.DeleteAsync(1);

        Assert.Empty(_tradeRepository.Items);
    }

    [Fact]
    public async Task QueryAsync_ReturnsFilteredPageWithRealizedGain()
    {
        _tradeRepository.Items.AddRange(
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 100m),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 130m)
        ]);
        TradeQueryRequest request = new() { Side = TradeSide.Sell };

        PagedResponse<TradeResponse> page = await _service.QueryAsync(request);

        TradeResponse sell = Assert.Single(page.Items);
        Assert.Equal(1, page.TotalCount);
        Assert.Equal(30m, sell.RealizedGain);
        Assert.False(sell.HasMissingCostBasis);
    }

    [Fact]
    public async Task QueryAsync_DateFilter_UsesItalianDays()
    {
        // 23:30 UTC on 31 December is already 1 January in Italy.
        _tradeRepository.Items.Add(TestTrades.Buy(1, "2025-12-31T23:30:00Z", quantity: 1m, amount: 10m));

        PagedResponse<TradeResponse> newYear = await _service.QueryAsync(
            new TradeQueryRequest { From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 1, 1) });
        PagedResponse<TradeResponse> newYearsEve = await _service.QueryAsync(
            new TradeQueryRequest { From = new DateOnly(2025, 12, 31), To = new DateOnly(2025, 12, 31) });

        Assert.Single(newYear.Items);
        Assert.Empty(newYearsEve.Items);
    }

    [Theory]
    [InlineData(0, 50)]
    [InlineData(1, 0)]
    [InlineData(1, TradeService.MaxPageSize + 1)]
    public async Task QueryAsync_InvalidPaging_ThrowsValidationException(int page, int pageSize)
    {
        TradeQueryRequest request = new() { Page = page, PageSize = pageSize };

        await Assert.ThrowsAsync<RequestValidationException>(() => _service.QueryAsync(request));
    }

    [Fact]
    public async Task QueryAsync_FromAfterTo_ThrowsValidationException()
    {
        TradeQueryRequest request = new() { From = new DateOnly(2026, 2, 1), To = new DateOnly(2026, 1, 1) };

        await Assert.ThrowsAsync<RequestValidationException>(() => _service.QueryAsync(request));
    }

    [Fact]
    public async Task GetInstrumentsAsync_ReturnsDistinctInstruments()
    {
        _tradeRepository.Items.AddRange(
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 1m, amount: 10m),
            TestTrades.Sell(2, "2025-02-10", quantity: 1m, amount: 10m),
            TestTrades.Buy(3, "2025-03-10", quantity: 1m, amount: 10m, isin: "US0378331005")
        ]);

        IReadOnlyList<InstrumentResponse> instruments = await _service.GetInstrumentsAsync();

        Assert.Equal(2, instruments.Count);
    }

    #region _validRequest
    private static TradeRequest _validRequest()
    {
        return new TradeRequest
        {
            Platform = Platform.TradeRepublic,
            ExecutedAtUtc = new DateTime(2024, 6, 3, 9, 0, 0, DateTimeKind.Utc),
            Side = TradeSide.Buy,
            AssetClass = AssetClass.Stock,
            GainIncomeType = GainIncomeType.OtherIncome,
            Isin = "IT0000072618",
            Name = "Intesa Sanpaolo",
            Quantity = 10m,
            Price = 3.5m,
            Amount = 35m,
            Fee = 1m,
            Tax = 0.04m,
            Currency = "EUR"
        };
    }
    #endregion
}
