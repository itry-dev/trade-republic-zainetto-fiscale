using StockTrading.Api.Data.Entities;
using StockTrading.Api.Dtos.Common;
using StockTrading.Api.Dtos.Trades;
using StockTrading.Api.Exceptions;

namespace StockTrading.Api.Services;

public interface ITradeService : IService<Trade, TradeRequest, TradeResponse>
{
    /// <exception cref="NotFoundException">The trade does not exist.</exception>
    Task<TradeResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a page of trades matching the filters, most recent first, with the realized gain of the sells.
    /// </summary>
    /// <exception cref="RequestValidationException">Paging or date filters are not valid.</exception>
    Task<PagedResponse<TradeResponse>> QueryAsync(TradeQueryRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<InstrumentResponse>> GetInstrumentsAsync(CancellationToken cancellationToken = default);
}
