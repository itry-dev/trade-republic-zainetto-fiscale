using System.Text.RegularExpressions;
using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Importing;

/// <summary>
/// Guesses the Italian tax classification of an instrument's gains.
/// The guess can be corrected by the user after the import.
/// </summary>
public static partial class GainIncomeTypeResolver
{
    #region Resolve
    public static GainIncomeType Resolve(AssetClass assetClass, string name, string? description)
    {
        if (assetClass != AssetClass.Fund)
        {
            return GainIncomeType.OtherIncome;
        }

        // Exchange traded commodities / products / notes are not funds for Italian tax purposes.
        string text = $"{name} {description}";
        bool isExchangeTradedProduct = _exchangeTradedProductRegex().IsMatch(text);
        if (isExchangeTradedProduct)
        {
            return GainIncomeType.OtherIncome;
        }

        return GainIncomeType.CapitalIncome;
    }
    #endregion

    // Matches "ETC", "ETP", "ETN" at the beginning of a word (e.g. "COPP.ETP2062").
    [GeneratedRegex(@"\bET[CPN]")]
    private static partial Regex _exchangeTradedProductRegex();
}
