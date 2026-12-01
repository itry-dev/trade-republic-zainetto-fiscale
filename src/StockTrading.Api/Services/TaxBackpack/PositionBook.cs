namespace StockTrading.Api.Services.TaxBackpack;

/// <summary>
/// Open positions per ISIN, valued at weighted average cost ("costo medio ponderato") as required by Italian rules.
/// </summary>
internal sealed class PositionBook
{
    // Fractional shares are exported with up to 6-10 decimals: differences below this are rounding noise.
    private const decimal _quantityTolerance = 0.000001m;

    private readonly Dictionary<string, Position> _positions = [];

    #region Buy
    public void Buy(string isin, decimal quantity, decimal cost)
    {
        Position position = _getOrCreate(isin);
        position.Quantity += quantity;
        position.TotalCost += cost;
    }
    #endregion

    #region CanSell
    /// <summary>
    /// True when the position holds at least the given quantity.
    /// </summary>
    public bool CanSell(string isin, decimal quantity)
    {
        Position position = _getOrCreate(isin);
        return position.Quantity + _quantityTolerance >= quantity;
    }
    #endregion

    #region Sell
    /// <summary>
    /// Removes the quantity from the position and returns its cost basis.
    /// Call <see cref="CanSell"/> first.
    /// </summary>
    public decimal Sell(string isin, decimal quantity)
    {
        Position position = _getOrCreate(isin);

        bool closesPosition = position.Quantity - quantity <= _quantityTolerance;
        if (closesPosition)
        {
            decimal fullCost = position.TotalCost;
            _positions.Remove(isin);
            return fullCost;
        }

        decimal averageCost = position.TotalCost / position.Quantity;
        decimal costBasis = averageCost * quantity;
        position.Quantity -= quantity;
        position.TotalCost -= costBasis;
        return costBasis;
    }
    #endregion

    #region Close
    /// <summary>
    /// Discards the position, e.g. when its history is incomplete.
    /// </summary>
    public void Close(string isin)
    {
        _positions.Remove(isin);
    }
    #endregion

    #region _getOrCreate
    private Position _getOrCreate(string isin)
    {
        bool exists = _positions.TryGetValue(isin, out Position? position);
        if (exists && position is not null)
        {
            return position;
        }

        Position newPosition = new();
        _positions[isin] = newPosition;
        return newPosition;
    }
    #endregion

    private sealed class Position
    {
        public decimal Quantity { get; set; }

        public decimal TotalCost { get; set; }
    }
}
