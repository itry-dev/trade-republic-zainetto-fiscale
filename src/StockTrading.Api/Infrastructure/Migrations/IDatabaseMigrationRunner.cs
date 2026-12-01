namespace StockTrading.Api.Infrastructure.Migrations;

/// <summary>
/// Applies the pending database migrations once. Kept separate from <see cref="DatabaseMigrator"/>,
/// so the retry logic can be tested without a database.
/// </summary>
public interface IDatabaseMigrationRunner
{
    Task MigrateAsync(CancellationToken cancellationToken);
}
