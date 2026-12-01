using StockTrading.Api.Data.Entities;
using StockTrading.Api.Data.Repositories;

namespace StockTrading.Tests.Fakes;

/// <summary>
/// In-memory trade repository: <see cref="InMemoryRepository{TEntity}.Items"/> simulates the rows on the database.
/// Queries reuse the production <see cref="TradeQueryExtensions"/>.
/// </summary>
internal sealed class FakeTradeRepository() : InMemoryRepository<Trade>((trade, id) => trade.Id = id), ITradeRepository
{
    #region GetExistingExternalIdsAsync
    public Task<HashSet<string>> GetExistingExternalIdsAsync(
        Platform platform,
        IReadOnlyCollection<string> externalIds,
        CancellationToken cancellationToken = default)
    {
        HashSet<string> existingIds = Items
            .Where(trade => trade.Platform == platform && externalIds.Contains(trade.ExternalId))
            .Select(trade => trade.ExternalId)
            .ToHashSet();

        return Task.FromResult(existingIds);
    }
    #endregion

    #region QueryAsync
    public Task<PagedResult<Trade>> QueryAsync(
        TradeFilter filter,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Trade> query = Items.AsQueryable().ApplyFilter(filter);
        List<Trade> pageItems = query.OrderByMostRecent().Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult(new PagedResult<Trade>(pageItems, query.Count()));
    }
    #endregion

    #region GetAllChronologicalAsync
    public Task<List<Trade>> GetAllChronologicalAsync(Platform? platform, CancellationToken cancellationToken = default)
    {
        TradeFilter filter = new() { Platform = platform };
        List<Trade> trades = Items.AsQueryable().ApplyFilter(filter).OrderChronologically().ToList();

        return Task.FromResult(trades);
    }
    #endregion

    #region GetInstrumentsAsync
    public Task<List<InstrumentInfo>> GetInstrumentsAsync(CancellationToken cancellationToken = default)
    {
        List<InstrumentInfo> instruments = Items
            .GroupBy(trade => trade.Isin)
            .Select(group => new InstrumentInfo(group.Key, group.Max(trade => trade.Name)!))
            .OrderBy(instrument => instrument.Name)
            .ToList();

        return Task.FromResult(instruments);
    }
    #endregion
}
