using StockTrading.Api.Data.Entities;
using StockTrading.Api.Importing;

namespace StockTrading.Tests.Importing;

public class GainIncomeTypeResolverTests
{
    [Theory]
    [InlineData(AssetClass.Stock)]
    [InlineData(AssetClass.Bond)]
    [InlineData(AssetClass.Derivative)]
    [InlineData(AssetClass.Other)]
    public void Resolve_NonFund_IsOtherIncome(AssetClass assetClass)
    {
        GainIncomeType result = GainIncomeTypeResolver.Resolve(assetClass, "Any name", null);

        Assert.Equal(GainIncomeType.OtherIncome, result);
    }

    [Fact]
    public void Resolve_Etf_IsCapitalIncome()
    {
        GainIncomeType result = GainIncomeTypeResolver.Resolve(
            AssetClass.Fund, "Core MSCI World USD (Acc)", "Buy trade IE00B4L5Y983 ISHSIII-CORE MSCI WORLD U.ETF");

        Assert.Equal(GainIncomeType.CapitalIncome, result);
    }

    [Theory]
    [InlineData("Physical Gold ETC", null)]
    [InlineData("Copper 3x Lev USD (Acc)", "Buy trade IE00B8JVMZ80 WITR MU.AS.I.COPP.ETP2062")]
    [InlineData("Some note", "ETN on index")]
    public void Resolve_ExchangeTradedProduct_IsOtherIncome(string name, string? description)
    {
        GainIncomeType result = GainIncomeTypeResolver.Resolve(AssetClass.Fund, name, description);

        Assert.Equal(GainIncomeType.OtherIncome, result);
    }
}
