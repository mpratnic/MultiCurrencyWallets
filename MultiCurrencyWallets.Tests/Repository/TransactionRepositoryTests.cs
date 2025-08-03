using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository;
using Xunit;

namespace MultiCurrencyWallets.Tests.Repository
{
    public class TransactionRepositoryTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetWalletTransactions_ReturnsTransactions_WhenWalletExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new TransactionRepository(context);
            var walletId = Guid.NewGuid();
            var walletCurrencyIdPLN = Guid.NewGuid();
            var walletCurrencyIdUSD = Guid.NewGuid();
            var transactions = new[]
            {
                new Transaction { 
                    Id = Guid.NewGuid(), 
                    WalletId = walletId, 
                    WalletCurrencyId = walletCurrencyIdUSD,
                    Amount = 100m,
                    Currency = "USD",
                    TransactionDate = DateTime.UtcNow.AddDays(-1),
                    Description = "Test transaction 1"
                },
                new Transaction { 
                    Id = Guid.NewGuid(), 
                    WalletId = walletId, 
                    WalletCurrencyId = walletCurrencyIdPLN,
                    Amount = 200m,
                    Currency = "PLN",
                    TransactionDate = DateTime.UtcNow,
                    Description = "Test transaction 2"
                }
            };
            await context.Transactions.AddRangeAsync(transactions);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetWalletTransactionsAsync(walletId);

            // Assert
            Assert.Equal(2, result.Count());
            // Should be ordered by date descending
            Assert.Equal(200m, result.First().Amount);
            Assert.Equal(100m, result.Last().Amount);
        }

        [Fact]
        public async Task GetWalletTransactions_ReturnsEmpty_WhenWalletDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new TransactionRepository(context);

            // Act
            var result = await repository.GetWalletTransactionsAsync(Guid.NewGuid());

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetWalletCurrencyTransactions_ReturnsTransactions_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new TransactionRepository(context);
            var walletId = Guid.NewGuid();
            var walletCurrencyIdPLN = Guid.NewGuid();
            var walletCurrencyIdUSD = Guid.NewGuid();
            var transactions = new[]
            {
                new Transaction { 
                    Id = Guid.NewGuid(), 
                    WalletId = walletId, 
                    WalletCurrencyId = walletCurrencyIdUSD,
                    Amount = 100m,
                    Currency = "USD",
                    TransactionDate = DateTime.UtcNow.AddDays(-1),
                    Description = "Test transaction 1"
                },
                new Transaction { 
                    Id = Guid.NewGuid(), 
                    WalletId = walletId, 
                    WalletCurrencyId = walletCurrencyIdPLN,
                    Amount = 200m,
                    Currency = "PLN",
                    TransactionDate = DateTime.UtcNow,
                    Description = "Test transaction 2"
                },
                new Transaction { 
                    Id = Guid.NewGuid(), 
                    WalletId = walletId, 
                    WalletCurrencyId = walletCurrencyIdUSD,
                    Amount = 300m,
                    Currency = "USD",
                    TransactionDate = DateTime.UtcNow,
                    Description = "Test transaction 3"
                }
            };
            await context.Transactions.AddRangeAsync(transactions);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetWalletCurrencyTransactionsAsync(walletId, "USD");

            // Assert
            Assert.Equal(2, result.Count());
            Assert.All(result, t => Assert.Equal("USD", t.Currency));
            // Should be ordered by date descending
            Assert.Equal(300m, result.First().Amount);
            Assert.Equal(100m, result.Last().Amount);
        }

        [Fact]
        public async Task GetWalletCurrencyTransactions_ReturnsEmpty_WhenNoneExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new TransactionRepository(context);

            // Act
            var result = await repository.GetWalletCurrencyTransactionsAsync(Guid.NewGuid(), "USD");

            // Assert
            Assert.Empty(result);
        }
    }
}
