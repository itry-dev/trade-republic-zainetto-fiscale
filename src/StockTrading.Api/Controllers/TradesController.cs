using Microsoft.AspNetCore.Mvc;
using StockTrading.Api.Dtos.Common;
using StockTrading.Api.Dtos.Trades;
using StockTrading.Api.Services;

namespace StockTrading.Api.Controllers;

[ApiController]
[Route("api/trades")]
public sealed class TradesController(ITradeService tradeService) : ControllerBase
{
    #region QueryAsync
    [HttpGet]
    public async Task<ActionResult<PagedResponse<TradeResponse>>> QueryAsync(
        [FromQuery] TradeQueryRequest request,
        CancellationToken cancellationToken)
    {
        PagedResponse<TradeResponse> response = await tradeService.QueryAsync(request, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region GetInstrumentsAsync
    [HttpGet("instruments")]
    public async Task<ActionResult<IReadOnlyList<InstrumentResponse>>> GetInstrumentsAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<InstrumentResponse> response = await tradeService.GetInstrumentsAsync(cancellationToken);
        return Ok(response);
    }
    #endregion

    #region GetByIdAsync
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TradeResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        TradeResponse response = await tradeService.GetByIdAsync(id, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region CreateAsync
    [HttpPost]
    public async Task<ActionResult<TradeResponse>> CreateAsync(
        [FromBody] TradeRequest request,
        CancellationToken cancellationToken)
    {
        TradeResponse response = await tradeService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = response.Id }, response);
    }
    #endregion

    #region UpdateAsync
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TradeResponse>> UpdateAsync(
        int id,
        [FromBody] TradeRequest request,
        CancellationToken cancellationToken)
    {
        TradeResponse response = await tradeService.UpdateAsync(id, request, cancellationToken);
        return Ok(response);
    }
    #endregion

    #region DeleteAsync
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        await tradeService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
    #endregion
}
