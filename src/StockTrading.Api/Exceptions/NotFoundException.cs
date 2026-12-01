namespace StockTrading.Api.Exceptions;

/// <summary>
/// The requested resource does not exist. Returned to the client as HTTP 404.
/// </summary>
public sealed class NotFoundException(string message) : Exception(message);
