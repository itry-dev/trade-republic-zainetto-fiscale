using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Data.Repositories;

/// <summary>
/// Generic data access for a persisted entity.
/// </summary>
public interface IRepository<TEntity> where TEntity : class, IDbEntity
{
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Remove(TEntity entity);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
