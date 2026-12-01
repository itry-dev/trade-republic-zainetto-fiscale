using Microsoft.AspNetCore.Mvc;
using StockTrading.Api.Dtos.Imports;
using StockTrading.Api.Services;

namespace StockTrading.Api.Controllers;

[ApiController]
[Route("api/imports")]
public sealed class ImportsController(IImportService importService) : ControllerBase
{
    #region GetPlatforms
    [HttpGet("platforms")]
    public ActionResult<IReadOnlyList<PlatformResponse>> GetPlatforms()
    {
        return Ok(importService.GetSupportedPlatforms());
    }
    #endregion

    #region ImportAsync
    /// <remarks>
    /// Invalid files and unsupported platforms are turned into HTTP 400 by ApiExceptionHandler.
    /// </remarks>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ImportResultResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ImportResultResponse>> ImportAsync(
        [FromForm] ImportFileForm form,
        CancellationToken cancellationToken)
    {
        // [Required] on the form guarantees both values are set when we get here.
        IFormFile file = form.File!;
        if (file.Length == 0)
        {
            ModelState.AddModelError(nameof(ImportFileForm.File), "The uploaded file is empty.");
            return ValidationProblem(ModelState);
        }

        await using Stream content = file.OpenReadStream();
        ImportRequest request = new(form.Platform!.Value, file.FileName, content);
        ImportResultResponse result = await importService.ImportAsync(request, cancellationToken);

        return Ok(result);
    }
    #endregion
}
