using Microsoft.AspNetCore.Mvc;
using StockTrading.Api.Data.Entities;
using StockTrading.Api.Dtos.TaxBackpack;
using StockTrading.Api.Services.TaxBackpack;

namespace StockTrading.Api.Controllers;

[ApiController]
[Route("api/tax-backpack")]
public sealed class TaxBackpackController(ITaxBackpackService taxBackpackService) : ControllerBase
{
    #region GetSummaryAsync
    /// <param name="platform">Optional: limit the summary to one platform.</param>
    [HttpGet]
    public async Task<ActionResult<TaxBackpackResponse>> GetSummaryAsync(
        [FromQuery] Platform? platform,
        CancellationToken cancellationToken)
    {
        TaxBackpackResponse response = await taxBackpackService.GetSummaryAsync(platform, cancellationToken);
        return Ok(response);
    }
    #endregion
}
