using StockTrading.Api.Data.Entities;
using StockTrading.Api.Data.Repositories;

namespace StockTrading.Tests.Fakes;

/// <summary>
/// In-memory repository for the tests: assigns ids on save, as the database would.
/// </summary>
internal class InMemoryRepository<TEntity>(Action<TEntity, int> setId) : IRepository<TEntity>
    where TEntity : class, IDbEntity
{
    public List<TEntity> Items { get; } = [];

    public int SaveChangesCount { get; private set; }

    #region GetByIdAsync
    public Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Items.FirstOrDefault(entity => entity.Id == id));
    }
    #endregion

    #region AddAsync
    public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Items.Add(entity);
        return Task.CompletedTask;
    }
    #endregion

    #region Remove
    public void Remove(TEntity entity)
    {
        Items.Remove(entity);
    }
    #endregion

    #region SaveChangesAsync
    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        int nextId = Items.Count == 0 ? 1 : Items.Max(entity => entity.Id) + 1;
        foreach (TEntity entity in Items.Where(entity => entity.Id == 0))
        {
            setId(entity, nextId);
            nextId++;
        }

        SaveChangesCount++;
        return Task.CompletedTask;
    }
    #endregion
}
