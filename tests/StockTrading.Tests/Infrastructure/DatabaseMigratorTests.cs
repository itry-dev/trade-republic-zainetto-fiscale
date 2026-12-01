using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using StockTrading.Api.Infrastructure.Migrations;
using StockTrading.Tests.Fakes;

namespace StockTrading.Tests.Infrastructure;

public class DatabaseMigratorTests
{
    [Fact]
    public async Task TryMigrateAsync_FirstAttemptSucceeds_RunsOnce()
    {
        FakeDatabaseMigrationRunner runner = new(failuresBeforeSuccess: 0);
        DatabaseMigrator migrator = _createMigrator(runner, maxAttempts: 3);

        bool migrated = await migrator.TryMigrateAsync(CancellationToken.None);

        Assert.True(migrated);
        Assert.Equal(1, runner.CallCount);
    }

    [Fact]
    public async Task TryMigrateAsync_FailsThenSucceeds_Retries()
    {
        FakeDatabaseMigrationRunner runner = new(failuresBeforeSuccess: 2);
        DatabaseMigrator migrator = _createMigrator(runner, maxAttempts: 3);

        bool migrated = await migrator.TryMigrateAsync(CancellationToken.None);

        Assert.True(migrated);
        Assert.Equal(3, runner.CallCount);
    }

    [Fact]
    public async Task TryMigrateAsync_AllAttemptsFail_ReturnsFalseWithoutThrowing()
    {
        FakeDatabaseMigrationRunner runner = new(failuresBeforeSuccess: int.MaxValue);
        DatabaseMigrator migrator = _createMigrator(runner, maxAttempts: 3);

        bool migrated = await migrator.TryMigrateAsync(CancellationToken.None);

        Assert.False(migrated);
        Assert.Equal(3, runner.CallCount);
    }

    [Fact]
    public async Task TryMigrateAsync_Disabled_DoesNotRun()
    {
        FakeDatabaseMigrationRunner runner = new(failuresBeforeSuccess: 0);
        DatabaseMigrator migrator = _createMigrator(runner, maxAttempts: 3, enabled: false);

        bool migrated = await migrator.TryMigrateAsync(CancellationToken.None);

        Assert.False(migrated);
        Assert.Equal(0, runner.CallCount);
    }

    [Fact]
    public async Task TryMigrateAsync_CancelledWhileWaiting_ReturnsFalseWithoutThrowing()
    {
        FakeDatabaseMigrationRunner runner = new(failuresBeforeSuccess: int.MaxValue);
        DatabaseMigrator migrator = _createMigrator(runner, maxAttempts: 3, retryDelay: TimeSpan.FromMinutes(10));
        using CancellationTokenSource cancellation = new(TimeSpan.FromMilliseconds(50));

        bool migrated = await migrator.TryMigrateAsync(cancellation.Token);

        Assert.False(migrated);
        Assert.Equal(1, runner.CallCount);
    }

    #region _createMigrator
    private static DatabaseMigrator _createMigrator(
        IDatabaseMigrationRunner runner,
        int maxAttempts,
        bool enabled = true,
        TimeSpan? retryDelay = null)
    {
        DatabaseMigrationOptions options = new()
        {
            Enabled = enabled,
            MaxAttempts = maxAttempts,
            RetryDelay = retryDelay ?? TimeSpan.Zero
        };

        return new DatabaseMigrator(runner, Options.Create(options), TimeProvider.System, NullLogger<DatabaseMigrator>.Instance);
    }
    #endregion
}
