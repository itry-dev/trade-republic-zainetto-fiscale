namespace StockTrading.Api.Infrastructure.Migrations;

/// <summary>Settings of the migration attempt made at startup (appsettings.json -> "DatabaseMigration").</summary>
public sealed class DatabaseMigrationOptions
{
    public const string SectionName = "DatabaseMigration";

    /// <summary>False skips the attempt: migrations are then applied by hand with "dotnet ef database update".</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Attempts before giving up; more than one helps when the database starts after the API (Docker).</summary>
    public int MaxAttempts { get; set; } = 5;

    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(5);
}
