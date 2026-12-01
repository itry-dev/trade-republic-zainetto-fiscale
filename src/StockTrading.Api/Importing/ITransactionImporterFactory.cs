using StockTrading.Api.Data.Entities;
using StockTrading.Api.Exceptions;

namespace StockTrading.Api.Importing;

public interface ITransactionImporterFactory
{
    IReadOnlyCollection<ITransactionImporter> Importers { get; }

    /// <exception cref="RequestValidationException">No importer is registered for the platform.</exception>
    ITransactionImporter Create(Platform platform);
}
