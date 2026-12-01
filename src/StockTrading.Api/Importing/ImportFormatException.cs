namespace StockTrading.Api.Importing;

/// <summary>
/// Thrown when the whole file cannot be imported (wrong format, missing columns...).
/// </summary>
public sealed class ImportFormatException(string message) : Exception(message);
