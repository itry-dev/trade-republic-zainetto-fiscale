using StockTrading.Api.Infrastructure.Migrations;

namespace StockTrading.Tests.Fakes;

/// <summary>Fails the first <c>failuresBeforeSuccess</c> calls, then succeeds.</summary>
internal sealed class FakeDatabaseMigrationRunner(int failuresBeforeSuccess) : IDatabaseMigrationRunner
{
    public int CallCount { get; private set; }

    #region MigrateAsync
    public Task MigrateAsync(CancellationToken cancellationToken)
    {
        CallCount++;
        if (CallCount <= failuresBeforeSuccess)
        {
            throw new InvalidOperationException("Database not reachable.");
        }

        return Task.CompletedTask;
    }
    #endregion
}
