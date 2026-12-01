using StockTrading.Api.Dtos.Imports;
using StockTrading.Api.Exceptions;
using StockTrading.Api.Importing;

namespace StockTrading.Api.Services;

public interface IImportService
{
    IReadOnlyList<PlatformResponse> GetSupportedPlatforms();

    /// <exception cref="RequestValidationException">The platform has no importer.</exception>
    /// <exception cref="ImportFormatException">The file is not a valid export of the platform.</exception>
    Task<ImportResultResponse> ImportAsync(ImportRequest request, CancellationToken cancellationToken = default);
}
