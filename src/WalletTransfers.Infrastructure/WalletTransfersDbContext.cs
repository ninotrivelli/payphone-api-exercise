using Microsoft.EntityFrameworkCore;
using WalletTransfers.Domain;

namespace WalletTransfers.Infrastructure;

public sealed class WalletTransfersDbContext(DbContextOptions<WalletTransfersDbContext> options) : DbContext(options)
{
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<Movement> Movements => Set<Movement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Wallet>(builder =>
        {
            builder.ToTable("Wallets");
            builder.HasKey(wallet => wallet.Id);
            builder.Property(wallet => wallet.Name).HasMaxLength(100).IsRequired();
            builder.Property(wallet => wallet.CreatedAt).IsRequired();
            builder.Property(wallet => wallet.UpdatedAt).IsRequired();
            builder.OwnsOne(wallet => wallet.DocumentId, documentId =>
            {
                documentId.Property(value => value.Value).HasColumnName("DocumentId").HasMaxLength(12).IsRequired();
                documentId.HasIndex(value => value.Value).IsUnique();
            });
            builder.OwnsOne(wallet => wallet.Balance, balance =>
            {
                balance.Property(value => value.Amount).HasColumnName("Balance").HasPrecision(18, 2).IsRequired();
            });
        });

        modelBuilder.Entity<Movement>(builder =>
        {
            builder.ToTable("Movements");
            builder.HasKey(movement => movement.Id);
            builder.Property(movement => movement.Type).HasConversion<string>().HasMaxLength(10).IsRequired();
            builder.Property(movement => movement.CreatedAt).IsRequired();
            builder.OwnsOne(movement => movement.Amount, amount =>
            {
                amount.Property(value => value.Amount).HasColumnName("Amount").HasPrecision(18, 2).IsRequired();
            });
            builder.HasIndex(movement => new { movement.WalletId, movement.CreatedAt });
        });
    }
}
