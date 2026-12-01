using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Data.Repositories;

public interface ITradeRepository : IRepository<Trade>
{
    /// <summary>
    /// Returns which of the given external ids are already stored for the platform.
    /// </summary>
    Task<HashSet<string>> GetExistingExternalIdsAsync(
        Platform platform,
        IReadOnlyCollection<string> externalIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a page of trades matching the filter, most recent first.
    /// </summary>
    Task<PagedResult<Trade>> QueryAsync(
        TradeFilter filter,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns every trade (optionally of one platform) from the oldest to the most recent.
    /// </summary>
    Task<List<Trade>> GetAllChronologicalAsync(Platform? platform, CancellationToken cancellationToken = default);

    Task<List<InstrumentInfo>> GetInstrumentsAsync(CancellationToken cancellationToken = default);
}
