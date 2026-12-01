namespace StockTrading.Api.Data.Entities;

/// <summary>
/// Italian tax classification of the capital gains produced by an instrument.
/// It decides whether a gain can absorb the losses stored in the tax backpack ("zainetto fiscale").
/// </summary>
public enum GainIncomeType
{
    /// <summary>
    /// "Redditi diversi" (stocks, ETC, ETN, bonds...): gains can offset previous losses.
    /// </summary>
    OtherIncome = 1,

    /// <summary>
    /// "Redditi di capitale" (ETF and other UCITS funds): gains can NOT offset previous losses,
    /// while losses are still "redditi diversi" and feed the tax backpack.
    /// </summary>
    CapitalIncome = 2
}
