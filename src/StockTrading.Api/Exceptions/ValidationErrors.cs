using System.Text.Json;

namespace StockTrading.Api.Exceptions;

/// <summary>
/// Collects validation errors per field. Field names are converted to camelCase to match the JSON payload.
/// </summary>
public sealed class ValidationErrors
{
    private readonly Dictionary<string, List<string>> _errors = [];

    public bool HasErrors => _errors.Count > 0;

    #region Add
    public void Add(string field, string message)
    {
        string key = JsonNamingPolicy.CamelCase.ConvertName(field);
        if (!_errors.TryGetValue(key, out List<string>? messages))
        {
            messages = [];
            _errors[key] = messages;
        }

        messages.Add(message);
    }
    #endregion

    #region ThrowIfAny
    /// <exception cref="RequestValidationException">At least one error was added.</exception>
    public void ThrowIfAny()
    {
        if (!HasErrors)
        {
            return;
        }

        Dictionary<string, string[]> errors = _errors.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray());
        throw new RequestValidationException(errors);
    }
    #endregion
}
