using System.ComponentModel.DataAnnotations;
using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Controllers;

/// <summary>
/// Multipart form sent by the upload page.
/// </summary>
public sealed class ImportFileForm
{
    [Required]
    public Platform? Platform { get; set; }

    [Required]
    public IFormFile? File { get; set; }
}
