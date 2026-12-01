using Microsoft.Extensions.Options;

namespace StockTrading.Api.Infrastructure.Migrations;

/// <summary>
/// Tries to apply the pending migrations at startup, retrying a few times.
/// It never throws: if every attempt fails the API starts anyway and the error is logged,
/// so a database that is down does not keep the whole application from starting.
/// </summary>
public sealed class DatabaseMigrator(
    IDatabaseMigrationRunner runner,
    IOptions<DatabaseMigrationOptions> options,
    TimeProvider timeProvider,
    ILogger<DatabaseMigrator> logger)
{
    private readonly DatabaseMigrationOptions _options = options.Value;

    #region TryMigrateAsync
    /// <summary>Returns true when the migrations were applied (or nothing was pending), false otherwise.</summary>
    public async Task<bool> TryMigrateAsync(CancellationToken cancellationToken)
    {
        if (!_options.Enabled)
        {
            logger.LogInformation("Database migration at startup is disabled.");
            return false;
        }

        int maxAttempts = Math.Max(1, _options.MaxAttempts);

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await runner.MigrateAsync(cancellationToken);
                logger.LogInformation("Database migrations applied.");
                return true;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning("Database migration cancelled.");
                return false;
            }
            catch (Exception exception)
            {
                if (attempt == maxAttempts)
                {
                    logger.LogError(exception, "Database migration failed after {Attempts} attempts; the API starts without it.", maxAttempts);
                    return false;
                }

                logger.LogWarning(
                    "Database migration attempt {Attempt} of {Attempts} failed: {Message}. Retrying in {Delay}.",
                    attempt, maxAttempts, exception.Message, _options.RetryDelay);
            }

            bool canRetry = await _waitBeforeRetryAsync(cancellationToken);
            if (!canRetry)
            {
                logger.LogWarning("Database migration cancelled.");
                return false;
            }
        }

        return false;
    }
    #endregion

    #region _waitBeforeRetryAsync
    /// <summary>Waits the retry delay; returns false instead of throwing when the application is shutting down.</summary>
    private async Task<bool> _waitBeforeRetryAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(_options.RetryDelay, timeProvider, cancellationToken);
            return true;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }
    #endregion
}
