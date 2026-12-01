using StockTrading.Api.Data.Entities;
using StockTrading.Api.Dtos.TaxBackpack;

namespace StockTrading.Api.Services.TaxBackpack;

public interface ITaxBackpackService
{
    /// <param name="platform">Platform to summarize; null for all platforms.</param>
    Task<TaxBackpackResponse> GetSummaryAsync(Platform? platform, CancellationToken cancellationToken = default);

    /// <summary>
    /// Realized result of every sell, by trade id.
    /// </summary>
    Task<IReadOnlyDictionary<int, TradeGainResult>> GetTradeResultsAsync(CancellationToken cancellationToken = default);
}
