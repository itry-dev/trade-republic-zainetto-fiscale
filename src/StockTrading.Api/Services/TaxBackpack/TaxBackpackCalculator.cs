using StockTrading.Api.Data.Entities;
using StockTrading.Api.Utilities;

namespace StockTrading.Api.Services.TaxBackpack;

/// <summary>
/// Computes realized gains/losses and the tax backpack ("zainetto fiscale") following the Italian
/// "regime amministrato" rules:
/// <list type="bullet">
/// <item>gains and losses are computed at weighted average cost per ISIN; fees are part of cost and proceeds,
/// the financial transaction tax (Tobin tax) is not deductible;</item>
/// <item>every loss ("redditi diversi") is stored and can offset gains realized afterwards,
/// until 31 December of the fourth year after the loss; oldest losses are used first;</item>
/// <item>only gains classified as <see cref="GainIncomeType.OtherIncome"/> can be offset:
/// ETF gains (<see cref="GainIncomeType.CapitalIncome"/>) are always taxed;</item>
/// <item>each platform keeps its own backpack.</item>
/// </list>
/// The class is stateless and does not access the database.
/// </summary>
public sealed class TaxBackpackCalculator
{
    public const decimal CapitalGainTaxRate = 0.26m;

    private const int _lossCarryForwardYears = 4;

    #region Calculate
    /// <param name="trades">Trades of any platform, in any order.</param>
    /// <param name="today">Italian date used to flag expired losses.</param>
    public TaxBackpackCalculation Calculate(IEnumerable<Trade> trades, DateOnly today)
    {
        TaxBackpackCalculation calculation = new(today);

        IEnumerable<IGrouping<Platform, Trade>> tradesByPlatform = trades.GroupBy(trade => trade.Platform);
        foreach (IGrouping<Platform, Trade> platformTrades in tradesByPlatform)
        {
            _calculatePlatform(platformTrades, calculation);
        }

        return calculation;
    }
    #endregion

    #region _calculatePlatform
    private static void _calculatePlatform(IEnumerable<Trade> trades, TaxBackpackCalculation calculation)
    {
        PositionBook positions = new();
        List<LossLot> lossLots = [];

        IEnumerable<Trade> chronologicalTrades = trades
            .OrderBy(trade => trade.ExecutedAtUtc)
            .ThenBy(trade => trade.Id);

        foreach (Trade trade in chronologicalTrades)
        {
            if (trade.Side == TradeSide.Buy)
            {
                _processBuy(trade, positions);
            }
            else
            {
                _processSell(trade, positions, lossLots, calculation);
            }
        }

        calculation.LossLots.AddRange(lossLots);
    }
    #endregion

    #region _processBuy
    private static void _processBuy(Trade trade, PositionBook positions)
    {
        // Purchase fees increase the cost; trade.Tax (Tobin tax) is not deductible and is ignored.
        decimal cost = trade.Amount + trade.Fee;
        positions.Buy(trade.Isin, trade.Quantity, cost);
    }
    #endregion

    #region _processSell
    private static void _processSell(
        Trade trade,
        PositionBook positions,
        List<LossLot> lossLots,
        TaxBackpackCalculation calculation)
    {
        DateOnly realizedOn = ItalianTime.ToItalianDate(trade.ExecutedAtUtc);

        bool hasCostBasis = positions.CanSell(trade.Isin, trade.Quantity);
        if (!hasCostBasis)
        {
            _registerMissingCostBasis(trade, realizedOn, positions, calculation);
            return;
        }

        decimal costBasis = positions.Sell(trade.Isin, trade.Quantity);
        decimal proceeds = trade.Amount - trade.Fee;
        decimal gain = _round(proceeds - costBasis);

        decimal offsetLoss = 0m;
        if (gain < 0m)
        {
            lossLots.Add(_newLossLot(trade, realizedOn, -gain));
        }
        else if (gain > 0m && trade.GainIncomeType == GainIncomeType.OtherIncome)
        {
            offsetLoss = _offsetGain(gain, realizedOn, lossLots);
        }

        decimal taxableGain = gain > 0m ? gain - offsetLoss : 0m;

        calculation.TradeResults[trade.Id] = new TradeGainResult
        {
            TradeId = trade.Id,
            RealizedOn = realizedOn,
            CostBasis = _round(costBasis),
            Proceeds = _round(proceeds),
            Gain = gain,
            OffsetLoss = offsetLoss,
            TaxableGain = taxableGain
        };
    }
    #endregion

    #region _registerMissingCostBasis
    // The sell exceeds the shares held, so its cost is unknown: it is excluded from the backpack
    // and reported, so the user can add the missing purchase.
    private static void _registerMissingCostBasis(
        Trade trade,
        DateOnly realizedOn,
        PositionBook positions,
        TaxBackpackCalculation calculation)
    {
        positions.Close(trade.Isin);

        calculation.TradeResults[trade.Id] = new TradeGainResult
        {
            TradeId = trade.Id,
            RealizedOn = realizedOn,
            HasMissingCostBasis = true
        };

        calculation.Warnings.Add(new TaxBackpackWarning(
            trade.Id,
            trade.Platform,
            trade.Isin,
            trade.Name,
            "The quantity sold exceeds the quantity held: a purchase is probably missing. The trade is excluded from the tax backpack."));
    }
    #endregion

    #region _offsetGain
    /// <summary>
    /// Uses the oldest losses still valid on <paramref name="realizedOn"/> to cover the gain.
    /// Returns the amount covered.
    /// </summary>
    private static decimal _offsetGain(decimal gain, DateOnly realizedOn, List<LossLot> lossLots)
    {
        decimal remainingGain = gain;

        foreach (LossLot lot in lossLots)
        {
            if (remainingGain == 0m)
            {
                break;
            }

            bool isUsable = lot.RemainingAmount > 0m && !lot.IsExpiredOn(realizedOn);
            if (!isUsable)
            {
                continue;
            }

            decimal usedAmount = Math.Min(lot.RemainingAmount, remainingGain);
            lot.UsedAmount += usedAmount;
            remainingGain -= usedAmount;
        }

        return gain - remainingGain;
    }
    #endregion

    #region _newLossLot
    private static LossLot _newLossLot(Trade trade, DateOnly realizedOn, decimal lossAmount)
    {
        return new LossLot
        {
            Platform = trade.Platform,
            TradeId = trade.Id,
            Isin = trade.Isin,
            Name = trade.Name,
            RealizedOn = realizedOn,
            Amount = lossAmount,
            ExpiresOn = new DateOnly(realizedOn.Year + _lossCarryForwardYears, 12, 31)
        };
    }
    #endregion

    #region _round
    private static decimal _round(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
    #endregion
}
