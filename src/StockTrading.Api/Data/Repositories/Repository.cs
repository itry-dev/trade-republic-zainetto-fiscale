using Microsoft.EntityFrameworkCore;
using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Data.Repositories;

public class Repository<TEntity>(AppDbContext dbContext) : IRepository<TEntity> where TEntity : class, IDbEntity
{
    protected AppDbContext DbContext { get; } = dbContext;

    protected DbSet<TEntity> Set => DbContext.Set<TEntity>();

    #region GetByIdAsync
    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Set.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }
    #endregion

    #region AddAsync
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Set.AddAsync(entity, cancellationToken);
    }
    #endregion

    #region Remove
    public void Remove(TEntity entity)
    {
        Set.Remove(entity);
    }
    #endregion

    #region SaveChangesAsync
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await DbContext.SaveChangesAsync(cancellationToken);
    }
    #endregion
}
