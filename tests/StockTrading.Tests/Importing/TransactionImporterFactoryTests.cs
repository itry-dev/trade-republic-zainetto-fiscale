using StockTrading.Api.Data.Entities;
using StockTrading.Api.Exceptions;
using StockTrading.Api.Importing;
using StockTrading.Api.Importing.TradeRepublic;

namespace StockTrading.Tests.Importing;

public class TransactionImporterFactoryTests
{
    private readonly TransactionImporterFactory _factory = new([new TradeRepublicImporter()]);

    [Fact]
    public void Create_RegisteredPlatform_ReturnsItsImporter()
    {
        ITransactionImporter importer = _factory.Create(Platform.TradeRepublic);

        Assert.IsType<TradeRepublicImporter>(importer);
    }

    [Fact]
    public void Create_UnknownPlatform_ThrowsRequestValidationException()
    {
        Assert.Throws<RequestValidationException>(() => _factory.Create((Platform)999));
    }

    [Fact]
    public void Importers_ContainsEveryRegisteredImporter()
    {
        Assert.Single(_factory.Importers);
    }
}
