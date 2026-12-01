using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Data.Repositories;

/// <summary>
/// Query building blocks for trades. Kept as plain LINQ so it works both on EF Core and in memory (tests).
/// </summary>
public static class TradeQueryExtensions
{
    #region ApplyFilter
    public static IQueryable<Trade> ApplyFilter(this IQueryable<Trade> query, TradeFilter filter)
    {
        if (filter.Platform is not null)
        {
            Platform platform = filter.Platform.Value;
            query = query.Where(trade => trade.Platform == platform);
        }

        if (filter.Side is not null)
        {
            TradeSide side = filter.Side.Value;
            query = query.Where(trade => trade.Side == side);
        }

        if (filter.AssetClass is not null)
        {
            AssetClass assetClass = filter.AssetClass.Value;
            query = query.Where(trade => trade.AssetClass == assetClass);
        }

        if (filter.GainIncomeType is not null)
        {
            GainIncomeType gainIncomeType = filter.GainIncomeType.Value;
            query = query.Where(trade => trade.GainIncomeType == gainIncomeType);
        }

        if (!string.IsNullOrWhiteSpace(filter.Isin))
        {
            string isin = filter.Isin.Trim().ToUpperInvariant();
            query = query.Where(trade => trade.Isin == isin);
        }

        if (filter.FromUtc is not null)
        {
            DateTime fromUtc = filter.FromUtc.Value;
            query = query.Where(trade => trade.ExecutedAtUtc >= fromUtc);
        }

        if (filter.ToUtcExclusive is not null)
        {
            DateTime toUtcExclusive = filter.ToUtcExclusive.Value;
            query = query.Where(trade => trade.ExecutedAtUtc < toUtcExclusive);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query = _applySearch(query, filter.Search);
        }

        return query;
    }
    #endregion

    #region OrderByMostRecent
    public static IQueryable<Trade> OrderByMostRecent(this IQueryable<Trade> query)
    {
        return query.OrderByDescending(trade => trade.ExecutedAtUtc).ThenByDescending(trade => trade.Id);
    }
    #endregion

    #region OrderChronologically
    public static IQueryable<Trade> OrderChronologically(this IQueryable<Trade> query)
    {
        return query.OrderBy(trade => trade.ExecutedAtUtc).ThenBy(trade => trade.Id);
    }
    #endregion

    #region _applySearch
    // ToLower on both sides makes the search case insensitive regardless of the database collation.
    private static IQueryable<Trade> _applySearch(IQueryable<Trade> query, string search)
    {
        string text = search.Trim().ToLower();

        return query.Where(trade =>
            trade.Name.ToLower().Contains(text)
            || trade.Isin.ToLower().Contains(text)
            || trade.ExternalId.ToLower().Contains(text)
            || (trade.Description != null && trade.Description.ToLower().Contains(text)));
    }
    #endregion
}
