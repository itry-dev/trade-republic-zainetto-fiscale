using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using StockTrading.Api.Data.Entities;

namespace StockTrading.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // MySQL does not store the DateTime kind: values are always saved as UTC, so they are read back as UTC.
    private static readonly ValueConverter<DateTime, DateTime> _utcDateTimeConverter =
        new(value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

    public DbSet<Trade> Trades => Set<Trade>();

    public DbSet<ImportBatch> ImportBatches => Set<ImportBatch>();

    #region OnModelCreating
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _configureImportBatch(modelBuilder);
        _configureTrade(modelBuilder);
    }
    #endregion

    #region _configureImportBatch
    private static void _configureImportBatch(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ImportBatch>(entity =>
        {
            entity.ToTable("import_batches");
            entity.Property(batch => batch.Platform).HasConversion<string>().HasMaxLength(50);
            entity.Property(batch => batch.FileName).HasMaxLength(260);
            entity.Property(batch => batch.ImportedAtUtc).HasConversion(_utcDateTimeConverter);
        });
    }
    #endregion

    #region _configureTrade
    private static void _configureTrade(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trade>(entity =>
        {
            entity.ToTable("trades");
            entity.Property(trade => trade.Platform).HasConversion<string>().HasMaxLength(50);
            entity.Property(trade => trade.ExternalId).HasMaxLength(100);
            entity.Property(trade => trade.ExecutedAtUtc).HasConversion(_utcDateTimeConverter);
            entity.Property(trade => trade.Side).HasConversion<string>().HasMaxLength(10);
            entity.Property(trade => trade.AssetClass).HasConversion<string>().HasMaxLength(20);
            entity.Property(trade => trade.GainIncomeType).HasConversion<string>().HasMaxLength(20);
            entity.Property(trade => trade.Isin).HasMaxLength(12);
            entity.Property(trade => trade.Name).HasMaxLength(200);
            entity.Property(trade => trade.Quantity).HasPrecision(28, 10);
            entity.Property(trade => trade.Price).HasPrecision(28, 10);
            entity.Property(trade => trade.Amount).HasPrecision(18, 4);
            entity.Property(trade => trade.Fee).HasPrecision(18, 4);
            entity.Property(trade => trade.Tax).HasPrecision(18, 4);
            entity.Property(trade => trade.Currency).HasMaxLength(3);
            entity.Property(trade => trade.Description).HasMaxLength(500);

            entity.HasIndex(trade => new { trade.Platform, trade.ExternalId }).IsUnique();
            entity.HasIndex(trade => trade.Isin);
            entity.HasIndex(trade => trade.ExecutedAtUtc);

            entity.HasOne(trade => trade.ImportBatch)
                .WithMany(batch => batch.Trades)
                .HasForeignKey(trade => trade.ImportBatchId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
    #endregion
}
