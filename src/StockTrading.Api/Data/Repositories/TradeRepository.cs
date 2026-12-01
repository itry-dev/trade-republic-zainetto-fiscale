using Microsoft.EntityFrameworkCore;
using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Data.Repositories;

public class TradeRepository(AppDbContext dbContext) : Repository<Trade>(dbContext), ITradeRepository
{
    #region GetExistingExternalIdsAsync
    public async Task<HashSet<string>> GetExistingExternalIdsAsync(
        Platform platform,
        IReadOnlyCollection<string> externalIds,
        CancellationToken cancellationToken = default)
    {
        if (externalIds.Count == 0)
        {
            return [];
        }

        List<string> existingIds = await Set
            .Where(trade => trade.Platform == platform && externalIds.Contains(trade.ExternalId))
            .Select(trade => trade.ExternalId)
            .ToListAsync(cancellationToken);

        return existingIds.ToHashSet();
    }
    #endregion

    #region QueryAsync
    public async Task<PagedResult<Trade>> QueryAsync(
        TradeFilter filter,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Trade> query = Set.AsNoTracking().ApplyFilter(filter);

        int totalCount = await query.CountAsync(cancellationToken);
        List<Trade> items = await query
            .OrderByMostRecent()
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Trade>(items, totalCount);
    }
    #endregion

    #region GetAllChronologicalAsync
    public async Task<List<Trade>> GetAllChronologicalAsync(Platform? platform, CancellationToken cancellationToken = default)
    {
        TradeFilter filter = new() { Platform = platform };

        return await Set
            .AsNoTracking()
            .ApplyFilter(filter)
            .OrderChronologically()
            .ToListAsync(cancellationToken);
    }
    #endregion

    #region GetInstrumentsAsync
    public async Task<List<InstrumentInfo>> GetInstrumentsAsync(CancellationToken cancellationToken = default)
    {
        // The database only returns the distinct ISIN/name pairs (a plain SELECT DISTINCT);
        // grouping and sorting run in memory, because the MySQL provider cannot translate
        // a GroupBy projected into a record and then sorted.
        var isinNamePairs = await Set
            .AsNoTracking()
            .Select(trade => new { trade.Isin, trade.Name })
            .Distinct()
            .ToListAsync(cancellationToken);

        // An ISIN can appear with different names (e.g. after a manual correction): one is enough.
        return isinNamePairs
            .GroupBy(pair => pair.Isin)
            .Select(group => new InstrumentInfo(group.Key, group.Max(pair => pair.Name)!))
            .OrderBy(instrument => instrument.Name)
            .ToList();
    }
    #endregion
}
