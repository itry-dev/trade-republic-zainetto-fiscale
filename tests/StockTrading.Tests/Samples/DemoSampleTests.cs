using StockTrading.Api.Data.Entities;
using StockTrading.Api.Importing;
using StockTrading.Api.Importing.TradeRepublic;
using StockTrading.Api.Services.TaxBackpack;

namespace StockTrading.Tests.Samples;

/// <summary>
/// Guards samples/trade-republic-demo.csv, used for the screenshots, the video and by people who want to try the app:
/// the file must import cleanly and show every tax backpack rule (expired loss, loss expiring soon,
/// FIFO offset, ETF gain not offset, ETC gain offset).
/// </summary>
public class DemoSampleTests
{
    private const string _sampleRelativePath = "samples/trade-republic-demo.csv";

    // Date the demo is designed for: the Telecom Italia loss expires at the end of this month.
    private static readonly DateOnly _today = new(2026, 12, 2);

    [Fact]
    public async Task DemoSample_ImportsAllTradesAndSkipsCashRows()
    {
        ImportParseResult parseResult = await _parseSampleAsync();

        Assert.Empty(parseResult.Errors);
        Assert.Equal(17, parseResult.Trades.Count);
        Assert.Equal(2, parseResult.SkippedRowCount);
    }

    [Fact]
    public async Task DemoSample_ShowsEveryTaxBackpackRule()
    {
        ImportParseResult parseResult = await _parseSampleAsync();
        List<Trade> trades = _toTrades(parseResult.Trades);

        TaxBackpackCalculation calculation = new TaxBackpackCalculator().Calculate(trades, _today);

        Assert.Empty(calculation.Warnings);
        Assert.Equal(329.40m, calculation.OffsetLosses);
        Assert.Equal(425.60m, calculation.AvailableLosses);
        Assert.Equal(43.00m, calculation.ExpiredLosses);
        Assert.Equal(110.66m, calculation.RecoverableTax);

        // Nexi: partly used, the rest expired on 31/12/2025.
        LossLot nexiLot = _lossLot(calculation, "IT0005366767");
        Assert.Equal(207.00m, nexiLot.Amount);
        Assert.Equal(43.00m, nexiLot.RemainingAmount);
        Assert.True(nexiLot.IsExpiredOn(_today));

        // Telecom Italia: still usable, but only until the end of this year.
        LossLot telecomLot = _lossLot(calculation, "IT0003497168");
        Assert.Equal(123.60m, telecomLot.RemainingAmount);
        Assert.Equal(new DateOnly(2026, 12, 31), telecomLot.ExpiresOn);
        Assert.False(telecomLot.IsExpiredOn(_today));

        // ETF gain ("redditi di capitale"): never offset, fully taxable.
        TradeGainResult etfSell = _sellResult(calculation, trades, "IE00BK5BQT80");
        Assert.Equal(68.50m, etfSell.Gain);
        Assert.Equal(0m, etfSell.OffsetLoss);
        Assert.Equal(68.50m, etfSell.TaxableGain);

        // ETC gain ("redditi diversi"): fully offset by the oldest valid loss.
        TradeGainResult etcSell = _sellResult(calculation, trades, "JE00B1VS3770");
        Assert.Equal(118.40m, etcSell.Gain);
        Assert.Equal(118.40m, etcSell.OffsetLoss);
        Assert.Equal(0m, etcSell.TaxableGain);
    }

    #region _parseSampleAsync
    private static async Task<ImportParseResult> _parseSampleAsync()
    {
        string samplePath = Path.Combine(_findRepositoryRoot(), _sampleRelativePath);
        await using FileStream content = File.OpenRead(samplePath);

        return await new TradeRepublicImporter().ParseAsync(content);
    }
    #endregion

    #region _findRepositoryRoot
    // Tests run from bin/<configuration>/<framework>: walk up until the solution file is found.
    private static string _findRepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "StockTrading.slnx")))
        {
            directory = directory.Parent;
        }

        if (directory is null)
        {
            throw new DirectoryNotFoundException("Repository root (StockTrading.slnx) not found.");
        }

        return directory.FullName;
    }
    #endregion

    #region _toTrades
    // Same values ImportService stores; ids follow the file order.
    private static List<Trade> _toTrades(IEnumerable<ParsedTrade> parsedTrades)
    {
        List<Trade> trades = [];
        foreach (ParsedTrade parsed in parsedTrades)
        {
            trades.Add(new Trade
            {
                Id = trades.Count + 1,
                Platform = Platform.TradeRepublic,
                ExternalId = parsed.ExternalId,
                ExecutedAtUtc = parsed.ExecutedAtUtc,
                Side = parsed.Side,
                AssetClass = parsed.AssetClass,
                GainIncomeType = parsed.GainIncomeType,
                Isin = parsed.Isin,
                Name = parsed.Name,
                Quantity = parsed.Quantity,
                Price = parsed.Price,
                Amount = parsed.Amount,
                Fee = parsed.Fee,
                Tax = parsed.Tax,
                Currency = parsed.Currency,
                Description = parsed.Description
            });
        }

        return trades;
    }
    #endregion

    #region _lossLot
    private static LossLot _lossLot(TaxBackpackCalculation calculation, string isin)
    {
        return Assert.Single(calculation.LossLots, lot => lot.Isin == isin);
    }
    #endregion

    #region _sellResult
    private static TradeGainResult _sellResult(TaxBackpackCalculation calculation, List<Trade> trades, string isin)
    {
        Trade sell = Assert.Single(trades, trade => trade.Isin == isin && trade.Side == TradeSide.Sell);
        return calculation.TradeResults[sell.Id];
    }
    #endregion
}
