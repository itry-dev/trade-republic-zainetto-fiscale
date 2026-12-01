using StockTrading.Api.Data.Entities;
using StockTrading.Api.Importing;

namespace StockTrading.Tests.Fakes;

/// <summary>
/// Importer that ignores the file and returns a predefined result.
/// </summary>
internal sealed class FakeTransactionImporter(ImportParseResult result) : ITransactionImporter
{
    public Platform Platform => Platform.TradeRepublic;

    public string DisplayName => "Fake platform";

    #region ParseAsync
    public Task<ImportParseResult> ParseAsync(Stream content, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(result);
    }
    #endregion
}
