namespace StockTrading.Api.Exceptions;

/// <summary>
/// The operation conflicts with the current state of the resource. Returned to the client as HTTP 409.
/// </summary>
public sealed class ConflictException(string message) : Exception(message);
