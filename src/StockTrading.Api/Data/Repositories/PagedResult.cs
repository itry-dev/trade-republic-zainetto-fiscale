namespace StockTrading.Api.Data.Repositories;

/// <param name="Items">Rows of the requested page.</param>
/// <param name="TotalCount">Rows matching the filter across all pages.</param>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);
