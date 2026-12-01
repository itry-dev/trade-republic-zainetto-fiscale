using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Importing.TradeRepublic;

/// <summary>
/// Imports the "full transaction export" CSV of Trade Republic.
/// Only rows with category TRADING and type BUY / SELL are trades: every other row
/// (card payments, transfers, dividends, interests, migrations...) is skipped.
/// </summary>
public sealed class TradeRepublicImporter : ITransactionImporter
{
    private const string _tradingCategory = "TRADING";
    private const string _buyType = "BUY";
    private const string _sellType = "SELL";

    private static readonly CultureInfo _culture = CultureInfo.InvariantCulture;

    private static readonly string[] _requiredColumns =
    [
        "datetime", "category", "type", "asset_class", "name", "symbol", "shares",
        "price", "amount", "fee", "tax", "currency", "description", "transaction_id"
    ];

    public Platform Platform => Platform.TradeRepublic;

    public string DisplayName => "Trade Republic";

    #region ParseAsync
    public async Task<ImportParseResult> ParseAsync(Stream content, CancellationToken cancellationToken = default)
    {
        using StreamReader reader = new(content, leaveOpen: true);
        using CsvReader csv = new(reader, _createConfiguration());

        await _readAndValidateHeaderAsync(csv);

        ImportParseResult result = new();
        while (await csv.ReadAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();
            _parseRow(csv, result);
        }

        return result;
    }
    #endregion

    #region _createConfiguration
    private static CsvConfiguration _createConfiguration()
    {
        return new CsvConfiguration(_culture)
        {
            Delimiter = ",",
            TrimOptions = TrimOptions.Trim,
            // Missing or malformed values are reported per row by _toParsedTrade.
            MissingFieldFound = null,
            BadDataFound = null,
            // Columns are validated once by _readAndValidateHeaderAsync.
            HeaderValidated = null
        };
    }
    #endregion

    #region _readAndValidateHeaderAsync
    private static async Task _readAndValidateHeaderAsync(CsvReader csv)
    {
        bool hasHeader = await csv.ReadAsync();
        if (!hasHeader)
        {
            throw new ImportFormatException("The file is empty.");
        }

        csv.ReadHeader();
        string[] header = csv.HeaderRecord ?? [];
        List<string> missingColumns = _requiredColumns.Except(header, StringComparer.OrdinalIgnoreCase).ToList();
        if (missingColumns.Count > 0)
        {
            throw new ImportFormatException(
                $"The file is not a valid Trade Republic export. Missing columns: {string.Join(", ", missingColumns)}.");
        }
    }
    #endregion

    #region _parseRow
    private static void _parseRow(CsvReader csv, ImportParseResult result)
    {
        int rowNumber = csv.Parser.Row;
        TradeRepublicCsvRow row = csv.GetRecord<TradeRepublicCsvRow>();

        if (!_isTrade(row))
        {
            result.SkippedRowCount++;
            return;
        }

        try
        {
            ParsedTrade trade = _toParsedTrade(row);
            result.Trades.Add(trade);
        }
        catch (FormatException exception)
        {
            result.Errors.Add(new ImportRowError(rowNumber, exception.Message));
        }
    }
    #endregion

    #region _isTrade
    private static bool _isTrade(TradeRepublicCsvRow row)
    {
        bool isTradingCategory = string.Equals(row.Category, _tradingCategory, StringComparison.OrdinalIgnoreCase);
        bool isBuyOrSell = string.Equals(row.Type, _buyType, StringComparison.OrdinalIgnoreCase)
            || string.Equals(row.Type, _sellType, StringComparison.OrdinalIgnoreCase);

        return isTradingCategory && isBuyOrSell;
    }
    #endregion

    #region _toParsedTrade
    /// <exception cref="FormatException">A required value is missing or invalid.</exception>
    private static ParsedTrade _toParsedTrade(TradeRepublicCsvRow row)
    {
        TradeSide side = string.Equals(row.Type, _buyType, StringComparison.OrdinalIgnoreCase)
            ? TradeSide.Buy
            : TradeSide.Sell;
        AssetClass assetClass = _toAssetClass(row.AssetClass);
        string name = CsvValueParser.ParseRequiredText(row.Name, "name");
        string? description = string.IsNullOrWhiteSpace(row.Description) ? null : row.Description;

        // Trade Republic exports shares and amount with the sign of the cash/position movement,
        // fees and taxes as negative numbers when paid.
        decimal shares = CsvValueParser.ParseRequiredDecimal(row.Shares, "shares", _culture);
        if (shares == 0m)
        {
            throw new FormatException("Field 'shares' must not be zero.");
        }

        decimal price = CsvValueParser.ParseRequiredDecimal(row.Price, "price", _culture);
        decimal amount = CsvValueParser.ParseRequiredDecimal(row.Amount, "amount", _culture);
        decimal fee = CsvValueParser.ParseOptionalDecimal(row.Fee, "fee", _culture);
        decimal tax = CsvValueParser.ParseOptionalDecimal(row.Tax, "tax", _culture);

        return new ParsedTrade
        {
            ExternalId = CsvValueParser.ParseRequiredText(row.TransactionId, "transaction_id"),
            ExecutedAtUtc = CsvValueParser.ParseUtcDateTime(row.DateTime, "datetime", _culture),
            Side = side,
            AssetClass = assetClass,
            GainIncomeType = GainIncomeTypeResolver.Resolve(assetClass, name, description),
            Isin = CsvValueParser.ParseRequiredText(row.Symbol, "symbol").ToUpperInvariant(),
            Name = name,
            Quantity = Math.Abs(shares),
            Price = Math.Abs(price),
            Amount = Math.Abs(amount),
            Fee = -fee,
            Tax = -tax,
            Currency = CsvValueParser.ParseRequiredText(row.Currency, "currency").ToUpperInvariant(),
            Description = description
        };
    }
    #endregion

    #region _toAssetClass
    private static AssetClass _toAssetClass(string value)
    {
        return value.Trim().ToUpperInvariant() switch
        {
            "STOCK" => AssetClass.Stock,
            "FUND" => AssetClass.Fund,
            "BOND" => AssetClass.Bond,
            "CRYPTO" => AssetClass.Crypto,
            "DERIVATIVE" => AssetClass.Derivative,
            _ => AssetClass.Other
        };
    }
    #endregion
}
