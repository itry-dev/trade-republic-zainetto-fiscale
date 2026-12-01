using Microsoft.EntityFrameworkCore;
using StockTrading.Api.Data;

namespace StockTrading.Api.Infrastructure.Migrations;

/// <summary>Applies the Entity Framework migrations in Data/Migrations that are not in the database yet.</summary>
public sealed class EfDatabaseMigrationRunner(AppDbContext dbContext) : IDatabaseMigrationRunner
{
    #region MigrateAsync
    public async Task MigrateAsync(CancellationToken cancellationToken)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);
    }
    #endregion
}
