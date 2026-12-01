using System.Globalization;
using StockTrading.Api.Importing;

namespace StockTrading.Tests.Importing;

public class CsvValueParserTests
{
    private static readonly CultureInfo _culture = CultureInfo.InvariantCulture;

    [Theory]
    [InlineData("4.051500", "4.0515")]
    [InlineData("-72.93", "-72.93")]
    [InlineData(" 18 ", "18")]
    public void ParseRequiredDecimal_ValidValue_ReturnsNumber(string value, string expected)
    {
        // Expected values are strings: attribute arguments cannot be decimal and double would lose precision.
        decimal expectedValue = decimal.Parse(expected, _culture);

        decimal result = CsvValueParser.ParseRequiredDecimal(value, "field", _culture);

        Assert.Equal(expectedValue, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("4.051.500,00")]
    public void ParseRequiredDecimal_InvalidValue_ThrowsFormatException(string value)
    {
        FormatException exception = Assert.Throws<FormatException>(
            () => CsvValueParser.ParseRequiredDecimal(value, "price", _culture));

        Assert.Contains("price", exception.Message);
    }

    [Fact]
    public void ParseOptionalDecimal_EmptyValue_ReturnsZero()
    {
        decimal result = CsvValueParser.ParseOptionalDecimal("", "fee", _culture);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void ParseUtcDateTime_IsoValue_ReturnsUtcDate()
    {
        DateTime result = CsvValueParser.ParseUtcDateTime("2025-10-01T06:21:45.415Z", "datetime", _culture);

        Assert.Equal(new DateTime(2025, 10, 1, 6, 21, 45, 415, DateTimeKind.Utc), result);
        Assert.Equal(DateTimeKind.Utc, result.Kind);
    }

    [Fact]
    public void ParseUtcDateTime_InvalidValue_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(() => CsvValueParser.ParseUtcDateTime("yesterday", "datetime", _culture));
    }

    [Fact]
    public void ParseRequiredText_EmptyValue_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(() => CsvValueParser.ParseRequiredText("  ", "symbol"));
    }
}
