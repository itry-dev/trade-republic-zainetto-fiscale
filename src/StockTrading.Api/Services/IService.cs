using StockTrading.Api.Data.Entities;
using StockTrading.Api.Exceptions;

namespace StockTrading.Api.Services;

/// <summary>
/// Standard write operations of a CRUD service. Services receive and return DTOs, never entities.
/// </summary>
/// <typeparam name="TEntity">Entity managed by the service.</typeparam>
/// <typeparam name="TRequest">DTO with the values to create / update.</typeparam>
/// <typeparam name="TResponse">DTO returned to the caller.</typeparam>
public interface IService<TEntity, TRequest, TResponse> where TEntity : class, IDbEntity
{
    /// <exception cref="RequestValidationException">The request is not valid.</exception>
    Task<TResponse> CreateAsync(TRequest request, CancellationToken cancellationToken = default);

    /// <exception cref="NotFoundException">The entity does not exist.</exception>
    /// <exception cref="RequestValidationException">The request is not valid.</exception>
    Task<TResponse> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken = default);

    /// <exception cref="NotFoundException">The entity does not exist.</exception>
    /// <exception cref="ConflictException">The entity cannot be deleted.</exception>
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
