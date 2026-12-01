using StockTrading.Api.Data.Entities;
using StockTrading.Api.Dtos.TaxBackpack;
using StockTrading.Api.Services.TaxBackpack;
using StockTrading.Tests.Fakes;

namespace StockTrading.Tests.Services.TaxBackpack;

public class TaxBackpackServiceTests
{
    private readonly FakeTradeRepository _tradeRepository = new();
    private readonly TaxBackpackService _service;

    public TaxBackpackServiceTests()
    {
        FixedTimeProvider timeProvider = new(new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero));
        _service = new TaxBackpackService(_tradeRepository, new TaxBackpackCalculator(), timeProvider);
    }

    [Fact]
    public async Task GetSummaryAsync_ReturnsTotalsYearsLotsAndWarnings()
    {
        _tradeRepository.Items.AddRange(
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 200m),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 150m),
            TestTrades.Buy(3, "2026-01-10", quantity: 10m, amount: 100m),
            TestTrades.Sell(4, "2026-02-10", quantity: 10m, amount: 120m),
            TestTrades.Sell(5, "2026-03-10", quantity: 1m, amount: 10m, isin: "US0378331005")
        ]);

        TaxBackpackResponse summary = await _service.GetSummaryAsync(null);

        Assert.Null(summary.Platform);
        Assert.Equal(new DateOnly(2026, 11, 20), summary.CalculatedOn);
        Assert.Equal(20m, summary.TotalGains);
        Assert.Equal(50m, summary.TotalLosses);
        Assert.Equal(-30m, summary.NetRealizedGain);
        Assert.Equal(20m, summary.OffsetLosses);
        Assert.Equal(30m, summary.AvailableLosses);
        Assert.Equal(7.80m, summary.RecoverableTax);

        Assert.Collection(
            summary.Years,
            year2025 => Assert.Equal(new YearSummaryResponse(2025, 0m, 50m, -50m, 0m), year2025),
            year2026 => Assert.Equal(new YearSummaryResponse(2026, 20m, 0m, 20m, 0m), year2026));

        LossLotResponse lot = Assert.Single(summary.LossLots);
        Assert.Equal(30m, lot.RemainingAmount);
        Assert.False(lot.IsExpired);

        Assert.Equal(5, Assert.Single(summary.Warnings).TradeId);
    }

    [Fact]
    public async Task GetSummaryAsync_WithPlatform_IgnoresOtherPlatforms()
    {
        _tradeRepository.Items.AddRange(
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 200m, platform: (Platform)2),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 150m, platform: (Platform)2)
        ]);

        TaxBackpackResponse summary = await _service.GetSummaryAsync(Platform.TradeRepublic);

        Assert.Equal(Platform.TradeRepublic, summary.Platform);
        Assert.Equal(0m, summary.AvailableLosses);
        Assert.Empty(summary.LossLots);
    }
}
