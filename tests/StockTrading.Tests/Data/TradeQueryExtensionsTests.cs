using StockTrading.Api.Data.Entities;
using StockTrading.Api.Data.Repositories;
using StockTrading.Tests.Fakes;

namespace StockTrading.Tests.Data;

public class TradeQueryExtensionsTests
{
    private readonly List<Trade> _trades;

    public TradeQueryExtensionsTests()
    {
        Trade intesaBuy = TestTrades.Buy(1, "2025-01-10", quantity: 10m, amount: 100m);
        intesaBuy.Name = "Intesa Sanpaolo";
        intesaBuy.Description = "Buy trade IT0000072618 INTESA SANPAOLO";

        Trade intesaSell = TestTrades.Sell(2, "2025-03-10", quantity: 10m, amount: 120m);
        intesaSell.Name = "Intesa Sanpaolo";

        Trade appleBuy = TestTrades.Buy(3, "2025-02-10", quantity: 1m, amount: 200m, isin: "US0378331005");
        appleBuy.Name = "Apple";

        _trades = [intesaBuy, intesaSell, appleBuy];
    }

    [Theory]
    [InlineData("intesa", 2)]
    [InlineData("SANPAOLO", 2)]
    [InlineData("us0378", 1)]
    [InlineData("buy trade", 1)]
    [InlineData("tx-3", 1)]
    [InlineData("nothing", 0)]
    public void ApplyFilter_Search_IsCaseInsensitiveOnTextFields(string search, int expectedCount)
    {
        List<Trade> result = _trades.AsQueryable().ApplyFilter(new TradeFilter { Search = search }).ToList();

        Assert.Equal(expectedCount, result.Count);
    }

    [Fact]
    public void ApplyFilter_CombinedFilters_AreAllApplied()
    {
        TradeFilter filter = new() { Side = TradeSide.Buy, Isin = "it0000072618", Platform = Platform.TradeRepublic };

        List<Trade> result = _trades.AsQueryable().ApplyFilter(filter).ToList();

        Assert.Equal(1, Assert.Single(result).Id);
    }

    [Fact]
    public void ApplyFilter_DateRange_IncludesFromAndExcludesTo()
    {
        TradeFilter filter = new()
        {
            FromUtc = TestTrades.ParseUtc("2025-02-10"),
            ToUtcExclusive = TestTrades.ParseUtc("2025-03-10")
        };

        List<Trade> result = _trades.AsQueryable().ApplyFilter(filter).ToList();

        Assert.Equal(3, Assert.Single(result).Id);
    }

    [Fact]
    public void OrderByMostRecent_SortsByDateDescending()
    {
        List<int> ids = _trades.AsQueryable().OrderByMostRecent().Select(trade => trade.Id).ToList();

        Assert.Equal([2, 3, 1], ids);
    }
}
