namespace StockTrading.Api.Data.Repositories;

/// <summary>
/// A traded instrument, used to fill the filter drop-down.
/// </summary>
public sealed record InstrumentInfo(string Isin, string Name);
