using System.Text.RegularExpressions;
using StockTrading.Api.Data.Entities;
using StockTrading.Api.Data.Repositories;
using StockTrading.Api.Dtos.Common;
using StockTrading.Api.Dtos.Trades;
using StockTrading.Api.Exceptions;
using StockTrading.Api.Services.TaxBackpack;
using StockTrading.Api.Utilities;

namespace StockTrading.Api.Services;

/// <summary>
/// Lists trades and lets the user create, correct or delete them.
/// </summary>
public sealed partial class TradeService(ITradeRepository tradeRepository, ITaxBackpackService taxBackpackService)
    : CrudService<Trade, TradeRequest, TradeResponse>(tradeRepository), ITradeService
{
    public const int MaxPageSize = 500;

    private const int _maxNameLength = 200;
    private const int _maxDescriptionLength = 500;
    private const string _manualExternalIdPrefix = "manual-";

    #region GetByIdAsync
    public async Task<TradeResponse> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        Trade trade = await GetRequiredAsync(id, cancellationToken);
        IReadOnlyDictionary<int, TradeGainResult> gainResults = await taxBackpackService.GetTradeResultsAsync(cancellationToken);

        return _withGain(ToResponse(trade), gainResults);
    }
    #endregion

    #region QueryAsync
    public async Task<PagedResponse<TradeResponse>> QueryAsync(TradeQueryRequest request, CancellationToken cancellationToken = default)
    {
        _validateQuery(request);

        TradeFilter filter = _toFilter(request);
        PagedResult<Trade> page = await tradeRepository.QueryAsync(filter, request.Page, request.PageSize, cancellationToken);
        IReadOnlyDictionary<int, TradeGainResult> gainResults = await taxBackpackService.GetTradeResultsAsync(cancellationToken);

        List<TradeResponse> items = page.Items
            .Select(trade => _withGain(ToResponse(trade), gainResults))
            .ToList();

        return new PagedResponse<TradeResponse>(items, page.TotalCount, request.Page, request.PageSize);
    }
    #endregion

    #region GetInstrumentsAsync
    public async Task<IReadOnlyList<InstrumentResponse>> GetInstrumentsAsync(CancellationToken cancellationToken = default)
    {
        List<InstrumentInfo> instruments = await tradeRepository.GetInstrumentsAsync(cancellationToken);
        return instruments.Select(instrument => new InstrumentResponse(instrument.Isin, instrument.Name)).ToList();
    }
    #endregion

    #region NewEntity
    protected override Trade NewEntity(TradeRequest request)
    {
        // Manual trades get a unique synthetic id, so they never collide with imported ones.
        return new Trade
        {
            ExternalId = $"{_manualExternalIdPrefix}{Guid.NewGuid():N}",
            ImportBatchId = null
        };
    }
    #endregion

    #region ValidateAsync
    protected override Task ValidateAsync(TradeRequest request, ValidationErrors errors, CancellationToken cancellationToken)
    {
        _validateEnums(request, errors);
        _validateTexts(request, errors);
        _validateNumbers(request, errors);

        if (request.ExecutedAtUtc == default)
        {
            errors.Add(nameof(TradeRequest.ExecutedAtUtc), "Execution date is required.");
        }

        return Task.CompletedTask;
    }
    #endregion

    #region ApplyAsync
    protected override Task ApplyAsync(Trade trade, TradeRequest request, CancellationToken cancellationToken)
    {
        trade.Platform = request.Platform;
        trade.ExecutedAtUtc = _toUtc(request.ExecutedAtUtc);
        trade.Side = request.Side;
        trade.AssetClass = request.AssetClass;
        trade.GainIncomeType = request.GainIncomeType;
        trade.Isin = request.Isin.Trim().ToUpperInvariant();
        trade.Name = request.Name.Trim();
        trade.Quantity = request.Quantity;
        trade.Price = request.Price;
        trade.Amount = request.Amount;
        trade.Fee = request.Fee;
        trade.Tax = request.Tax;
        trade.Currency = request.Currency.Trim().ToUpperInvariant();
        trade.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        trade.IsManuallyEdited = true;

        return Task.CompletedTask;
    }
    #endregion

    #region ToResponse
    protected override TradeResponse ToResponse(Trade trade)
    {
        return new TradeResponse
        {
            Id = trade.Id,
            Platform = trade.Platform,
            ExternalId = trade.ExternalId,
            ExecutedAtUtc = trade.ExecutedAtUtc,
            Side = trade.Side,
            AssetClass = trade.AssetClass,
            GainIncomeType = trade.GainIncomeType,
            Isin = trade.Isin,
            Name = trade.Name,
            Quantity = trade.Quantity,
            Price = trade.Price,
            Amount = trade.Amount,
            Fee = trade.Fee,
            Tax = trade.Tax,
            Currency = trade.Currency,
            Description = trade.Description,
            IsManuallyEdited = trade.IsManuallyEdited,
            ImportBatchId = trade.ImportBatchId
        };
    }
    #endregion

    #region _withGain
    private static TradeResponse _withGain(TradeResponse response, IReadOnlyDictionary<int, TradeGainResult> gainResults)
    {
        bool found = gainResults.TryGetValue(response.Id, out TradeGainResult? gainResult);
        if (!found || gainResult is null)
        {
            return response;
        }

        return response with
        {
            RealizedGain = gainResult.Gain,
            OffsetLoss = gainResult.OffsetLoss,
            HasMissingCostBasis = gainResult.HasMissingCostBasis
        };
    }
    #endregion

    #region _validateQuery
    private static void _validateQuery(TradeQueryRequest request)
    {
        ValidationErrors errors = new();

        if (request.Page < 1)
        {
            errors.Add(nameof(TradeQueryRequest.Page), "Page must be greater than zero.");
        }

        if (request.PageSize < 1 || request.PageSize > MaxPageSize)
        {
            errors.Add(nameof(TradeQueryRequest.PageSize), $"Page size must be between 1 and {MaxPageSize}.");
        }

        if (request.From is not null && request.To is not null && request.From > request.To)
        {
            errors.Add(nameof(TradeQueryRequest.To), "End date must not be before start date.");
        }

        errors.ThrowIfAny();
    }
    #endregion

    #region _toFilter
    private static TradeFilter _toFilter(TradeQueryRequest request)
    {
        DateTime? fromUtc = null;
        if (request.From is not null)
        {
            fromUtc = ItalianTime.StartOfDayUtc(request.From.Value);
        }

        // "To" is inclusive: the filter stops at the beginning of the following day.
        DateTime? toUtcExclusive = null;
        if (request.To is not null)
        {
            toUtcExclusive = ItalianTime.StartOfDayUtc(request.To.Value.AddDays(1));
        }

        return new TradeFilter
        {
            Search = request.Search,
            Platform = request.Platform,
            Side = request.Side,
            AssetClass = request.AssetClass,
            GainIncomeType = request.GainIncomeType,
            Isin = request.Isin,
            FromUtc = fromUtc,
            ToUtcExclusive = toUtcExclusive
        };
    }
    #endregion

    #region _validateEnums
    private static void _validateEnums(TradeRequest request, ValidationErrors errors)
    {
        if (!Enum.IsDefined(request.Platform))
        {
            errors.Add(nameof(TradeRequest.Platform), "Platform is not valid.");
        }

        if (!Enum.IsDefined(request.Side))
        {
            errors.Add(nameof(TradeRequest.Side), "Side must be Buy or Sell.");
        }

        if (!Enum.IsDefined(request.AssetClass))
        {
            errors.Add(nameof(TradeRequest.AssetClass), "Asset class is not valid.");
        }

        if (!Enum.IsDefined(request.GainIncomeType))
        {
            errors.Add(nameof(TradeRequest.GainIncomeType), "Gain income type is not valid.");
        }
    }
    #endregion

    #region _validateTexts
    private static void _validateTexts(TradeRequest request, ValidationErrors errors)
    {
        string isin = request.Isin.Trim().ToUpperInvariant();
        if (!_isinRegex().IsMatch(isin))
        {
            errors.Add(nameof(TradeRequest.Isin), "ISIN must be 12 characters: 2 letters, 9 letters or digits, 1 digit.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors.Add(nameof(TradeRequest.Name), "Name is required.");
        }
        else if (request.Name.Trim().Length > _maxNameLength)
        {
            errors.Add(nameof(TradeRequest.Name), $"Name must be at most {_maxNameLength} characters.");
        }

        if (!_currencyRegex().IsMatch(request.Currency.Trim().ToUpperInvariant()))
        {
            errors.Add(nameof(TradeRequest.Currency), "Currency must be a 3-letter ISO code.");
        }

        if (request.Description is not null && request.Description.Trim().Length > _maxDescriptionLength)
        {
            errors.Add(nameof(TradeRequest.Description), $"Description must be at most {_maxDescriptionLength} characters.");
        }
    }
    #endregion

    #region _validateNumbers
    private static void _validateNumbers(TradeRequest request, ValidationErrors errors)
    {
        if (request.Quantity <= 0m)
        {
            errors.Add(nameof(TradeRequest.Quantity), "Quantity must be greater than zero.");
        }

        if (request.Price < 0m)
        {
            errors.Add(nameof(TradeRequest.Price), "Price must not be negative.");
        }

        if (request.Amount < 0m)
        {
            errors.Add(nameof(TradeRequest.Amount), "Amount must not be negative.");
        }
    }
    #endregion

    #region _toUtc
    private static DateTime _toUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
    #endregion

    [GeneratedRegex("^[A-Z]{2}[A-Z0-9]{9}[0-9]$")]
    private static partial Regex _isinRegex();

    [GeneratedRegex("^[A-Z]{3}$")]
    private static partial Regex _currencyRegex();
}
