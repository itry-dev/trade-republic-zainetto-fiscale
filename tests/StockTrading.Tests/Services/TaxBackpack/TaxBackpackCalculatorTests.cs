using StockTrading.Api.Data.Entities;
using StockTrading.Api.Services.TaxBackpack;
using StockTrading.Tests.Fakes;

namespace StockTrading.Tests.Services.TaxBackpack;

public class TaxBackpackCalculatorTests
{
    private const string _etfIsin = "IE00BMW42637";
    private static readonly DateOnly _today = new(2026, 11, 20);

    private readonly TaxBackpackCalculator _calculator = new();

    [Fact]
    public void Calculate_Gain_IncludesFeesAndIgnoresFinancialTransactionTax()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 100m, fee: 1m, tax: 0.10m),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 150m, fee: 1m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        TradeGainResult sell = result.TradeResults[2];
        Assert.Equal(101m, sell.CostBasis);
        Assert.Equal(149m, sell.Proceeds);
        Assert.Equal(48m, sell.Gain);
        Assert.Equal(48m, sell.TaxableGain);
        Assert.False(result.TradeResults.ContainsKey(1));
    }

    [Fact]
    public void Calculate_MultipleBuys_UsesWeightedAverageCost()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 100m),
            TestTrades.Buy(2, "2025-01-20", quantity: 10m, amount: 200m),
            TestTrades.Sell(3, "2025-02-10", quantity: 5m, amount: 100m),
            TestTrades.Sell(4, "2025-03-10", quantity: 15m, amount: 300m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(75m, result.TradeResults[3].CostBasis);
        Assert.Equal(25m, result.TradeResults[3].Gain);
        Assert.Equal(225m, result.TradeResults[4].CostBasis);
        Assert.Equal(75m, result.TradeResults[4].Gain);
    }

    [Fact]
    public void Calculate_PositionClosedAndReopened_StartsFromNewCost()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 100m),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 100m),
            TestTrades.Buy(3, "2025-03-10", quantity: 10m, amount: 200m),
            TestTrades.Sell(4, "2025-04-10", quantity: 10m, amount: 250m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(0m, result.TradeResults[2].Gain);
        Assert.Equal(50m, result.TradeResults[4].Gain);
    }

    [Fact]
    public void Calculate_FractionalSharesSoldTogether_ClosePosition()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-01-14T11:31:16.692Z", quantity: 0.511662m, amount: 2.07m),
            TestTrades.Buy(2, "2025-01-14T11:31:16.692Z", quantity: 18m, amount: 72.93m),
            TestTrades.Sell(3, "2025-02-10", quantity: 18.511662m, amount: 80m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(75m, result.TradeResults[3].CostBasis);
        Assert.Equal(5m, result.TradeResults[3].Gain);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void Calculate_Loss_CreatesLotExpiringAfterFourYears()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-05-10", quantity: 10m, amount: 200m),
            TestTrades.Sell(2, "2025-06-01", quantity: 10m, amount: 150m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(-50m, result.TradeResults[2].Gain);
        LossLot lot = Assert.Single(result.LossLots);
        Assert.Equal(50m, lot.Amount);
        Assert.Equal(new DateOnly(2029, 12, 31), lot.ExpiresOn);
        Assert.Equal(50m, result.AvailableLosses);
        Assert.Equal(13m, result.RecoverableTax);
    }

    [Fact]
    public void Calculate_GainAfterLoss_IsOffsetByTheBackpack()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 200m),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 150m),
            TestTrades.Buy(3, "2025-03-10", quantity: 10m, amount: 100m),
            TestTrades.Sell(4, "2025-04-10", quantity: 10m, amount: 130m),
            TestTrades.Buy(5, "2025-05-10", quantity: 10m, amount: 100m),
            TestTrades.Sell(6, "2025-06-10", quantity: 10m, amount: 140m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(30m, result.TradeResults[4].OffsetLoss);
        Assert.Equal(0m, result.TradeResults[4].TaxableGain);
        Assert.Equal(20m, result.TradeResults[6].OffsetLoss);
        Assert.Equal(20m, result.TradeResults[6].TaxableGain);
        Assert.Equal(50m, result.OffsetLosses);
        Assert.Equal(0m, result.AvailableLosses);
    }

    [Fact]
    public void Calculate_GainBeforeLoss_IsNotOffset()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 100m),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 130m),
            TestTrades.Buy(3, "2025-03-10", quantity: 10m, amount: 200m),
            TestTrades.Sell(4, "2025-04-10", quantity: 10m, amount: 150m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(30m, result.TradeResults[2].TaxableGain);
        Assert.Equal(50m, result.AvailableLosses);
    }

    [Fact]
    public void Calculate_EtfGain_DoesNotUseTheBackpack()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 200m),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 150m),
            TestTrades.Buy(3, "2025-03-10", quantity: 10m, amount: 100m, isin: _etfIsin, gainIncomeType: GainIncomeType.CapitalIncome),
            TestTrades.Sell(4, "2025-04-10", quantity: 10m, amount: 130m, isin: _etfIsin, gainIncomeType: GainIncomeType.CapitalIncome)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(0m, result.TradeResults[4].OffsetLoss);
        Assert.Equal(30m, result.TradeResults[4].TaxableGain);
        Assert.Equal(50m, result.AvailableLosses);
    }

    [Fact]
    public void Calculate_EtfLoss_FeedsTheBackpack()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 200m, isin: _etfIsin, gainIncomeType: GainIncomeType.CapitalIncome),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 160m, isin: _etfIsin, gainIncomeType: GainIncomeType.CapitalIncome)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(40m, Assert.Single(result.LossLots).Amount);
    }

    [Fact]
    public void Calculate_GainAfterExpiry_DoesNotUseExpiredLoss()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2020-04-10", quantity: 10m, amount: 200m),
            TestTrades.Sell(2, "2020-05-01", quantity: 10m, amount: 150m),
            TestTrades.Buy(3, "2025-01-10", quantity: 10m, amount: 100m),
            TestTrades.Sell(4, "2025-02-01", quantity: 10m, amount: 130m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(0m, result.TradeResults[4].OffsetLoss);
        Assert.Equal(50m, result.ExpiredLosses);
        Assert.Equal(0m, result.AvailableLosses);
        Assert.Equal(0m, result.RecoverableTax);
    }

    [Fact]
    public void Calculate_GainOnExpiryDay_StillUsesTheLoss()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2020-04-10", quantity: 10m, amount: 200m),
            TestTrades.Sell(2, "2020-05-01", quantity: 10m, amount: 150m),
            TestTrades.Buy(3, "2024-12-01", quantity: 10m, amount: 100m),
            TestTrades.Sell(4, "2024-12-31", quantity: 10m, amount: 130m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(30m, result.TradeResults[4].OffsetLoss);
        Assert.Equal(20m, result.ExpiredLosses);
    }

    [Fact]
    public void Calculate_SeveralLosses_UsesTheOldestFirst()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2023-01-10", quantity: 10m, amount: 130m),
            TestTrades.Sell(2, "2023-02-10", quantity: 10m, amount: 100m),
            TestTrades.Buy(3, "2024-01-10", quantity: 10m, amount: 130m),
            TestTrades.Sell(4, "2024-02-10", quantity: 10m, amount: 100m),
            TestTrades.Buy(5, "2025-01-10", quantity: 10m, amount: 100m),
            TestTrades.Sell(6, "2025-02-10", quantity: 10m, amount: 140m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(30m, result.LossLots[0].UsedAmount);
        Assert.Equal(10m, result.LossLots[1].UsedAmount);
        Assert.Equal(20m, result.AvailableLosses);
    }

    [Fact]
    public void Calculate_SellWithoutPurchase_IsReportedAndExcluded()
    {
        Trade[] trades = [TestTrades.Sell(1, "2025-02-10", quantity: 10m, amount: 150m)];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        TradeGainResult sell = result.TradeResults[1];
        Assert.True(sell.HasMissingCostBasis);
        Assert.Null(sell.Gain);
        Assert.Equal(1, Assert.Single(result.Warnings).TradeId);
        Assert.Empty(result.LossLots);
    }

    [Fact]
    public void Calculate_DifferentPlatforms_KeepSeparateBackpacks()
    {
        Platform otherPlatform = (Platform)2;
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 200m),
            TestTrades.Sell(2, "2025-02-10", quantity: 10m, amount: 150m),
            TestTrades.Buy(3, "2025-03-10", quantity: 10m, amount: 100m, platform: otherPlatform),
            TestTrades.Sell(4, "2025-04-10", quantity: 10m, amount: 130m, platform: otherPlatform)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        Assert.Equal(0m, result.TradeResults[4].OffsetLoss);
        Assert.Equal(50m, result.AvailableLosses);
    }

    [Fact]
    public void Calculate_LossOnNewYearsEveInUtc_BelongsToTheItalianYear()
    {
        Trade[] trades =
        [
            TestTrades.Buy(1, "2025-12-01", quantity: 10m, amount: 200m),
            TestTrades.Sell(2, "2025-12-31T23:30:00Z", quantity: 10m, amount: 150m)
        ];

        TaxBackpackCalculation result = _calculator.Calculate(trades, _today);

        LossLot lot = Assert.Single(result.LossLots);
        Assert.Equal(new DateOnly(2026, 1, 1), lot.RealizedOn);
        Assert.Equal(new DateOnly(2030, 12, 31), lot.ExpiresOn);
    }
}
