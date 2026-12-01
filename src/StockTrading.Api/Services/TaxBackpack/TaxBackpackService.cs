using StockTrading.Api.Data.Entities;
using StockTrading.Api.Data.Repositories;
using StockTrading.Api.Dtos.TaxBackpack;
using StockTrading.Api.Utilities;

namespace StockTrading.Api.Services.TaxBackpack;

/// <summary>
/// Loads the trades and runs <see cref="TaxBackpackCalculator"/>.
/// Results are not stored: they are recomputed each time, so manual corrections are reflected immediately.
/// </summary>
public sealed class TaxBackpackService(
    ITradeRepository tradeRepository,
    TaxBackpackCalculator calculator,
    TimeProvider timeProvider) : ITaxBackpackService
{
    #region GetSummaryAsync
    public async Task<TaxBackpackResponse> GetSummaryAsync(Platform? platform, CancellationToken cancellationToken = default)
    {
        TaxBackpackCalculation calculation = await _calculateAsync(platform, cancellationToken);

        List<TradeGainResult> realizedResults = calculation.TradeResults.Values
            .Where(result => result.Gain is not null)
            .ToList();
        decimal totalGains = realizedResults.Where(result => result.Gain > 0m).Sum(result => result.Gain!.Value);
        decimal totalLosses = -realizedResults.Where(result => result.Gain < 0m).Sum(result => result.Gain!.Value);

        return new TaxBackpackResponse
        {
            Platform = platform,
            CalculatedOn = calculation.CalculatedOn,
            TaxRate = TaxBackpackCalculator.CapitalGainTaxRate,
            TotalGains = totalGains,
            TotalLosses = totalLosses,
            NetRealizedGain = totalGains - totalLosses,
            OffsetLosses = calculation.OffsetLosses,
            AvailableLosses = calculation.AvailableLosses,
            ExpiredLosses = calculation.ExpiredLosses,
            RecoverableTax = calculation.RecoverableTax,
            Years = _toYearSummaries(realizedResults),
            LossLots = _toLossLotResponses(calculation),
            Warnings = calculation.Warnings
                .Select(warning => new TaxBackpackWarningResponse(
                    warning.TradeId, warning.Platform, warning.Isin, warning.Name, warning.Message))
                .ToList()
        };
    }
    #endregion

    #region GetTradeResultsAsync
    public async Task<IReadOnlyDictionary<int, TradeGainResult>> GetTradeResultsAsync(CancellationToken cancellationToken = default)
    {
        TaxBackpackCalculation calculation = await _calculateAsync(null, cancellationToken);
        return calculation.TradeResults;
    }
    #endregion

    #region _calculateAsync
    private async Task<TaxBackpackCalculation> _calculateAsync(Platform? platform, CancellationToken cancellationToken)
    {
        List<Trade> trades = await tradeRepository.GetAllChronologicalAsync(platform, cancellationToken);
        DateOnly today = ItalianTime.ToItalianDate(timeProvider.GetUtcNow().UtcDateTime);

        return calculator.Calculate(trades, today);
    }
    #endregion

    #region _toYearSummaries
    private static List<YearSummaryResponse> _toYearSummaries(List<TradeGainResult> realizedResults)
    {
        return realizedResults
            .GroupBy(result => result.RealizedOn.Year)
            .OrderBy(group => group.Key)
            .Select(group =>
            {
                decimal gains = group.Where(result => result.Gain > 0m).Sum(result => result.Gain!.Value);
                decimal losses = -group.Where(result => result.Gain < 0m).Sum(result => result.Gain!.Value);
                decimal taxableGains = group.Sum(result => result.TaxableGain);
                return new YearSummaryResponse(group.Key, gains, losses, gains - losses, taxableGains);
            })
            .ToList();
    }
    #endregion

    #region _toLossLotResponses
    private static List<LossLotResponse> _toLossLotResponses(TaxBackpackCalculation calculation)
    {
        return calculation.LossLots
            .OrderBy(lot => lot.ExpiresOn)
            .ThenBy(lot => lot.RealizedOn)
            .Select(lot => new LossLotResponse(
                lot.Platform,
                lot.TradeId,
                lot.Isin,
                lot.Name,
                lot.RealizedOn,
                lot.Amount,
                lot.UsedAmount,
                lot.RemainingAmount,
                lot.ExpiresOn,
                lot.IsExpiredOn(calculation.CalculatedOn)))
            .ToList();
    }
    #endregion
}
