using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<WalletCurrency> WalletCurrencies { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Broker> Brokers { get; set; }
        public DbSet<CurrencyRate> CurrencyRates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Wallet configuration
            modelBuilder.Entity<Wallet>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // WalletCurrency configuration
            modelBuilder.Entity<WalletCurrency>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(3);
                entity.Property(e => e.Balance).HasPrecision(18, 8);
                entity.HasOne<Wallet>()
                    .WithMany()
                    .HasForeignKey(e => e.WalletId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Transaction configuration
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 8);
                entity.Property(e => e.Currency).IsRequired().HasMaxLength(3);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.HasOne<Wallet>()
                    .WithMany()
                    .HasForeignKey(e => e.WalletId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<WalletCurrency>()
                    .WithMany()
                    .HasForeignKey(e => e.WalletCurrencyId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Broker configuration
            modelBuilder.Entity<Broker>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.BaseCurrency).IsRequired().HasMaxLength(3);
            });

            // CurrencyRate configuration
            modelBuilder.Entity<CurrencyRate>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BaseCurrency).IsRequired().HasMaxLength(3);
                entity.Property(e => e.TargetCurrency).IsRequired().HasMaxLength(3);
                entity.Property(e => e.Rate).HasPrecision(18, 8);
                entity.HasIndex(e => new { e.BaseCurrency, e.TargetCurrency }).IsUnique();
            });
        }
    }
}
