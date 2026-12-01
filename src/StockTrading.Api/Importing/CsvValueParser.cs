using System.Globalization;

namespace StockTrading.Api.Importing;

/// <summary>
/// Converts raw CSV text values, raising errors with a readable message.
/// Shared by all the importers.
/// </summary>
public static class CsvValueParser
{
    #region ParseRequiredDecimal
    /// <exception cref="FormatException">The value is empty or not a valid number.</exception>
    public static decimal ParseRequiredDecimal(string? value, string fieldName, IFormatProvider formatProvider)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new FormatException($"Field '{fieldName}' is required.");
        }

        return _parseDecimal(value, fieldName, formatProvider);
    }
    #endregion

    #region ParseOptionalDecimal
    /// <summary>
    /// Returns zero when the value is empty.
    /// </summary>
    /// <exception cref="FormatException">The value is not a valid number.</exception>
    public static decimal ParseOptionalDecimal(string? value, string fieldName, IFormatProvider formatProvider)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return 0m;
        }

        return _parseDecimal(value, fieldName, formatProvider);
    }
    #endregion

    #region ParseUtcDateTime
    /// <summary>
    /// Parses a date/time, assuming UTC when the value has no time zone.
    /// </summary>
    /// <exception cref="FormatException">The value is empty or not a valid date.</exception>
    public static DateTime ParseUtcDateTime(string? value, string fieldName, IFormatProvider formatProvider)
    {
        const DateTimeStyles styles = DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal;

        bool parsed = DateTime.TryParse(value?.Trim(), formatProvider, styles, out DateTime result);
        if (!parsed)
        {
            throw new FormatException($"Field '{fieldName}' contains an invalid date: '{value}'.");
        }

        return result;
    }
    #endregion

    #region ParseRequiredText
    /// <exception cref="FormatException">The value is empty.</exception>
    public static string ParseRequiredText(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new FormatException($"Field '{fieldName}' is required.");
        }

        return value.Trim();
    }
    #endregion

    #region _parseDecimal
    private static decimal _parseDecimal(string value, string fieldName, IFormatProvider formatProvider)
    {
        bool parsed = decimal.TryParse(value.Trim(), NumberStyles.Number, formatProvider, out decimal result);
        if (!parsed)
        {
            throw new FormatException($"Field '{fieldName}' contains an invalid number: '{value}'.");
        }

        return result;
    }
    #endregion
}
