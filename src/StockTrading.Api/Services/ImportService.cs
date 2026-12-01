using StockTrading.Api.Data.Entities;
using StockTrading.Api.Data.Repositories;
using StockTrading.Api.Dtos.Imports;
using StockTrading.Api.Importing;

namespace StockTrading.Api.Services;

/// <summary>
/// Parses an uploaded file with the importer of its platform and saves the new trades.
/// Trades already imported (same platform and external id) are ignored.
/// </summary>
public sealed class ImportService(
    ITransactionImporterFactory importerFactory,
    ITradeRepository tradeRepository,
    IRepository<ImportBatch> importBatchRepository,
    TimeProvider timeProvider) : IImportService
{
    #region GetSupportedPlatforms
    public IReadOnlyList<PlatformResponse> GetSupportedPlatforms()
    {
        return importerFactory.Importers
            .Select(importer => new PlatformResponse(importer.Platform, importer.DisplayName))
            .OrderBy(platform => platform.DisplayName)
            .ToList();
    }
    #endregion

    #region ImportAsync
    public async Task<ImportResultResponse> ImportAsync(ImportRequest request, CancellationToken cancellationToken = default)
    {
        ITransactionImporter importer = importerFactory.Create(request.Platform);
        ImportParseResult parseResult = await importer.ParseAsync(request.Content, cancellationToken);

        List<string> externalIds = parseResult.Trades.Select(trade => trade.ExternalId).ToList();
        HashSet<string> knownExternalIds = await tradeRepository.GetExistingExternalIdsAsync(
            request.Platform, externalIds, cancellationToken);

        ImportBatch batch = new()
        {
            Platform = request.Platform,
            FileName = request.FileName,
            ImportedAtUtc = timeProvider.GetUtcNow().UtcDateTime,
            SkippedCount = parseResult.SkippedRowCount,
            ErrorCount = parseResult.Errors.Count
        };

        foreach (ParsedTrade parsedTrade in parseResult.Trades)
        {
            // Add returns false when the id is already known: from the database or earlier in the same file.
            bool isNew = knownExternalIds.Add(parsedTrade.ExternalId);
            if (!isNew)
            {
                batch.DuplicateCount++;
                continue;
            }

            batch.Trades.Add(_toEntity(parsedTrade, request.Platform));
        }

        batch.ImportedCount = batch.Trades.Count;

        await importBatchRepository.AddAsync(batch, cancellationToken);
        await importBatchRepository.SaveChangesAsync(cancellationToken);

        return _toResponse(batch, parseResult.Errors);
    }
    #endregion

    #region _toEntity
    private static Trade _toEntity(ParsedTrade parsedTrade, Platform platform)
    {
        return new Trade
        {
            Platform = platform,
            ExternalId = parsedTrade.ExternalId,
            ExecutedAtUtc = parsedTrade.ExecutedAtUtc,
            Side = parsedTrade.Side,
            AssetClass = parsedTrade.AssetClass,
            GainIncomeType = parsedTrade.GainIncomeType,
            Isin = parsedTrade.Isin,
            Name = parsedTrade.Name,
            Quantity = parsedTrade.Quantity,
            Price = parsedTrade.Price,
            Amount = parsedTrade.Amount,
            Fee = parsedTrade.Fee,
            Tax = parsedTrade.Tax,
            Currency = parsedTrade.Currency,
            Description = parsedTrade.Description,
            IsManuallyEdited = false
        };
    }
    #endregion

    #region _toResponse
    private static ImportResultResponse _toResponse(ImportBatch batch, IEnumerable<ImportRowError> errors)
    {
        return new ImportResultResponse
        {
            ImportBatchId = batch.Id,
            Platform = batch.Platform,
            FileName = batch.FileName,
            ImportedCount = batch.ImportedCount,
            DuplicateCount = batch.DuplicateCount,
            SkippedCount = batch.SkippedCount,
            Errors = errors.Select(error => new ImportRowErrorResponse(error.RowNumber, error.Message)).ToList()
        };
    }
    #endregion
}
