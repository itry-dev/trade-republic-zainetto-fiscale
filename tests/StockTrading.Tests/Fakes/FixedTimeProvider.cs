namespace StockTrading.Tests.Fakes;

internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    #region GetUtcNow
    public override DateTimeOffset GetUtcNow()
    {
        return now;
    }
    #endregion
}
