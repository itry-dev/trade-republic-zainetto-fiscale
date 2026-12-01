using StockTrading.Api.Data.Entities;
using StockTrading.Api.Data.Repositories;
using StockTrading.Api.Exceptions;

namespace StockTrading.Api.Services;

/// <summary>
/// Common flow of the CRUD services: load, validate, apply, save, map.
/// Concrete services only implement the entity specific steps.
/// </summary>
public abstract class CrudService<TEntity, TRequest, TResponse>(IRepository<TEntity> repository)
    : IService<TEntity, TRequest, TResponse>
    where TEntity : class, IDbEntity
{
    protected IRepository<TEntity> Repository { get; } = repository;

    #region CreateAsync
    public async Task<TResponse> CreateAsync(TRequest request, CancellationToken cancellationToken = default)
    {
        await _validateAsync(request, cancellationToken);

        TEntity entity = NewEntity(request);
        await ApplyAsync(entity, request, cancellationToken);

        await Repository.AddAsync(entity, cancellationToken);
        await Repository.SaveChangesAsync(cancellationToken);

        return ToResponse(entity);
    }
    #endregion

    #region UpdateAsync
    public async Task<TResponse> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken = default)
    {
        TEntity entity = await GetRequiredAsync(id, cancellationToken);
        await _validateAsync(request, cancellationToken);

        await ApplyAsync(entity, request, cancellationToken);
        await Repository.SaveChangesAsync(cancellationToken);

        return ToResponse(entity);
    }
    #endregion

    #region DeleteAsync
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        TEntity entity = await GetRequiredAsync(id, cancellationToken);

        bool canDelete = await CanDeleteAsync(entity, cancellationToken);
        if (!canDelete)
        {
            throw new ConflictException($"{typeof(TEntity).Name} with id {id} cannot be deleted.");
        }

        Repository.Remove(entity);
        await Repository.SaveChangesAsync(cancellationToken);
    }
    #endregion

    #region GetRequiredAsync
    /// <exception cref="NotFoundException">The entity does not exist.</exception>
    protected async Task<TEntity> GetRequiredAsync(int id, CancellationToken cancellationToken)
    {
        TEntity? entity = await Repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException($"{typeof(TEntity).Name} with id {id} was not found.");
        }

        return entity;
    }
    #endregion

    #region ValidateAsync
    /// <summary>
    /// Adds to <paramref name="errors"/> every problem found in the request. No errors by default.
    /// </summary>
    protected virtual Task ValidateAsync(TRequest request, ValidationErrors errors, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
    #endregion

    #region CanDeleteAsync
    /// <summary>
    /// Override to forbid the deletion of some entities. Everything can be deleted by default.
    /// </summary>
    protected virtual Task<bool> CanDeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }
    #endregion

    #region NewEntity
    /// <summary>
    /// Creates the entity for <see cref="CreateAsync"/>, setting only the values that cannot change later.
    /// </summary>
    protected abstract TEntity NewEntity(TRequest request);
    #endregion

    #region ApplyAsync
    /// <summary>
    /// Copies the request values onto the entity. Used by both create and update.
    /// </summary>
    protected abstract Task ApplyAsync(TEntity entity, TRequest request, CancellationToken cancellationToken);
    #endregion

    #region ToResponse
    protected abstract TResponse ToResponse(TEntity entity);
    #endregion

    #region _validateAsync
    private async Task _validateAsync(TRequest request, CancellationToken cancellationToken)
    {
        ValidationErrors errors = new();
        await ValidateAsync(request, errors, cancellationToken);
        errors.ThrowIfAny();
    }
    #endregion
}
