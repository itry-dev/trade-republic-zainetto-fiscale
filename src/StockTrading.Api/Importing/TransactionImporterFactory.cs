using StockTrading.Api.Data.Entities;
using StockTrading.Api.Exceptions;

namespace StockTrading.Api.Importing;

/// <summary>
/// Picks the importer matching the requested platform among the ones registered in DI.
/// </summary>
public sealed class TransactionImporterFactory : ITransactionImporterFactory
{
    private readonly Dictionary<Platform, ITransactionImporter> _importersByPlatform;

    public TransactionImporterFactory(IEnumerable<ITransactionImporter> importers)
    {
        _importersByPlatform = importers.ToDictionary(importer => importer.Platform);
    }

    public IReadOnlyCollection<ITransactionImporter> Importers => _importersByPlatform.Values;

    #region Create
    public ITransactionImporter Create(Platform platform)
    {
        bool found = _importersByPlatform.TryGetValue(platform, out ITransactionImporter? importer);
        if (!found || importer is null)
        {
            throw new RequestValidationException("platform", $"No importer is available for platform '{platform}'.");
        }

        return importer;
    }
    #endregion
}
