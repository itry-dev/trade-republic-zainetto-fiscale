namespace StockTrading.Api.Data.Entities;

/// <summary>
/// Marker interface implemented by every entity persisted on the database.
/// </summary>
public interface IDbEntity
{
    int Id { get; }
}
