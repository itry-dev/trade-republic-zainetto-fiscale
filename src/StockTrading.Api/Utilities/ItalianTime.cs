namespace StockTrading.Api.Utilities;

/// <summary>
/// Conversions between UTC and the Italian calendar day, which is the one that matters for tax purposes
/// (a trade at 23:30 UTC on 31 December belongs to the next year in Italy).
/// </summary>
public static class ItalianTime
{
    private static readonly TimeZoneInfo _timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Rome");

    #region ToItalianDate
    public static DateOnly ToItalianDate(DateTime utcDateTime)
    {
        DateTime utc = DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
        DateTime italianDateTime = TimeZoneInfo.ConvertTimeFromUtc(utc, _timeZone);
        return DateOnly.FromDateTime(italianDateTime);
    }
    #endregion

    #region StartOfDayUtc
    /// <summary>
    /// Returns the UTC instant when the given Italian day starts.
    /// </summary>
    public static DateTime StartOfDayUtc(DateOnly italianDate)
    {
        DateTime italianMidnight = italianDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(italianMidnight, _timeZone);
    }
    #endregion
}
