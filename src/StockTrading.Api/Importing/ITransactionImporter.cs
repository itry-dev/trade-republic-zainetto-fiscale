using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Importing;

/// <summary>
/// Reads the transaction export of a specific platform and extracts the trades.
/// Add a new implementation (and register it in DI) to support a new platform.
/// </summary>
public interface ITransactionImporter
{
    Platform Platform { get; }

    string DisplayName { get; }

    /// <exception cref="ImportFormatException">The file is not a valid export of this platform.</exception>
    Task<ImportParseResult> ParseAsync(Stream content, CancellationToken cancellationToken = default);
}
