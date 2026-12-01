namespace StockTrading.Api.Exceptions;

/// <summary>
/// The request contains invalid values. Returned to the client as HTTP 400 with the errors per field.
/// </summary>
public sealed class RequestValidationException : Exception
{
    public RequestValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public RequestValidationException(string field, string message)
        : this(new Dictionary<string, string[]> { [field] = [message] })
    {
    }

    /// <summary>
    /// Error messages grouped by field name (camelCase, as in the JSON payload).
    /// </summary>
    public IDictionary<string, string[]> Errors { get; }
}
