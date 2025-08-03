using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository;
using Xunit;

namespace MultiCurrencyWallets.Tests.Repository
{
    public class WalletCurrencyRepositoryTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetByWalletAndCurrency_ReturnsWalletCurrency_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletCurrencyRepository(context);
            var walletId = Guid.NewGuid();
            var walletCurrency = new WalletCurrency
            {
                Id = Guid.NewGuid(),
                WalletId = walletId,
                Currency = "USD",
                Balance = 100m
            };
            await context.WalletCurrencies.AddAsync(walletCurrency);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetByWalletAndCurrencyAsync(walletId, "USD");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(walletCurrency.Id, result.Id);
            Assert.Equal(walletCurrency.Balance, result.Balance);
        }

        [Fact]
        public async Task GetByWalletAndCurrency_ReturnsNull_WhenDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletCurrencyRepository(context);

            // Act
            var result = await repository.GetByWalletAndCurrencyAsync(Guid.NewGuid(), "USD");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateBalance_UpdatesBalance_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletCurrencyRepository(context);
            var walletCurrency = new WalletCurrency
            {
                Id = Guid.NewGuid(),
                WalletId = Guid.NewGuid(),
                Currency = "USD",
                Balance = 100m
            };
            await context.WalletCurrencies.AddAsync(walletCurrency);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.UpdateBalanceAsync(walletCurrency.Id, 200m);

            // Assert
            Assert.True(result);
            var updated = await context.WalletCurrencies.FindAsync(walletCurrency.Id);
            Assert.NotNull(updated);
            Assert.Equal(200m, updated.Balance);
        }

        [Fact]
        public async Task UpdateBalance_ReturnsFalse_WhenDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletCurrencyRepository(context);

            // Act
            var result = await repository.UpdateBalanceAsync(Guid.NewGuid(), 100m);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task GetBalance_ReturnsBalance_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletCurrencyRepository(context);
            var walletCurrency = new WalletCurrency
            {
                Id = Guid.NewGuid(),
                WalletId = Guid.NewGuid(),
                Currency = "USD",
                Balance = 100m
            };
            await context.WalletCurrencies.AddAsync(walletCurrency);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetBalanceAsync(walletCurrency.Id);

            // Assert
            Assert.Equal(100m, result);
        }

        [Fact]
        public async Task GetBalance_ReturnsZero_WhenDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletCurrencyRepository(context);

            // Act
            var result = await repository.GetBalanceAsync(Guid.NewGuid());

            // Assert
            Assert.Equal(0m, result);
        }

        [Fact]
        public async Task GetByWalletId_ReturnsAllCurrencies_WhenWalletExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletCurrencyRepository(context);
            var walletId = Guid.NewGuid();
            var currencies = new[]
            {
                new WalletCurrency { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD", Balance = 100m },
                new WalletCurrency { Id = Guid.NewGuid(), WalletId = walletId, Currency = "EUR", Balance = 200m }
            };
            await context.WalletCurrencies.AddRangeAsync(currencies);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetByWalletIdAsync(walletId);

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, wc => wc.Currency == "USD" && wc.Balance == 100m);
            Assert.Contains(result, wc => wc.Currency == "EUR" && wc.Balance == 200m);
        }

        [Fact]
        public async Task GetByWalletId_ReturnsEmptyList_WhenWalletDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletCurrencyRepository(context);

            // Act
            var result = await repository.GetByWalletIdAsync(Guid.NewGuid());

            // Assert
            Assert.Empty(result);
        }
    }
}
