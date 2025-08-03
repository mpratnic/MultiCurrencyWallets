using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository;
using Xunit;

namespace MultiCurrencyWallets.Tests.Repository
{
    public class CurrencyRateRepositoryTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetRate_ReturnsRate_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new CurrencyRateRepository(context);
            var rate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "USD",
                TargetCurrency = "EUR",
                Rate = 0.85m,
                EffectiveDate = DateTime.UtcNow
            };
            await context.CurrencyRates.AddAsync(rate);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetRateAsync("USD", "EUR");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(rate.Rate, result.Rate);
        }

        [Fact]
        public async Task GetRate_ReturnsNull_WhenDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new CurrencyRateRepository(context);

            // Act
            var result = await repository.GetRateAsync("USD", "EUR");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetExchangeRate_ReturnsSameRate_WhenSameCurrency()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new CurrencyRateRepository(context);

            // Act
            var result = await repository.GetExchangeRateAsync("USD", "USD");

            // Assert
            Assert.Equal(1m, result);
        }

        [Fact]
        public async Task GetExchangeRate_ReturnsDirectRate_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new CurrencyRateRepository(context);
            var rate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "USD",
                TargetCurrency = "EUR",
                Rate = 0.85m,
                EffectiveDate = DateTime.UtcNow
            };
            await context.CurrencyRates.AddAsync(rate);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetExchangeRateAsync("USD", "EUR");

            // Assert
            Assert.Equal(0.85m, result);
        }

        [Fact]
        public async Task GetExchangeRate_ReturnsInverseRate_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new CurrencyRateRepository(context);
            var rate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "EUR",
                TargetCurrency = "USD",
                Rate = 1.18m,
                EffectiveDate = DateTime.UtcNow
            };
            await context.CurrencyRates.AddAsync(rate);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetExchangeRateAsync("USD", "EUR");

            // Assert
            Assert.Equal(1 / 1.18m, result);
        }

        [Fact]
        public async Task GetExchangeRate_CalculatesViaBaseCurrency_WhenDirectRateNotExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new CurrencyRateRepository(context);
            
            // Set up broker with base currency
            var broker = new Broker
            {
                Id = Guid.NewGuid(),
                Name = "Test Broker",
                BaseCurrency = "USD",
                Description = "Test Broker Description"
            };
            await context.Brokers.AddAsync(broker);

            // Set up rates through USD
            var eurUsdRate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "EUR",
                TargetCurrency = "USD",
                Rate = 1.18m,
                EffectiveDate = DateTime.UtcNow
            };
            var usdJpyRate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "USD",
                TargetCurrency = "JPY",
                Rate = 110m,
                EffectiveDate = DateTime.UtcNow
            };
            await context.CurrencyRates.AddRangeAsync(new[] { eurUsdRate, usdJpyRate });
            await context.SaveChangesAsync();
            

            // Act
            var result = await repository.GetExchangeRateAsync("EUR", "JPY");

            // Assert
            // EUR -> USD -> JPY = 1.18 * 110
            Assert.Equal(1.18m * 110m, result);
        }

        [Fact]
        public async Task GetExchangeRate_ThrowsException_WhenNoRateFound()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new CurrencyRateRepository(context);
            var broker = new Broker
            {
                Id = Guid.NewGuid(),
                Name = "Test Broker",
                BaseCurrency = "USD",
                Description = "Test Broker Description"
            };
            await context.Brokers.AddAsync(broker);
            await context.SaveChangesAsync();

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => repository.GetExchangeRateAsync("GBP", "JPY")
            );
        }

        [Fact]
        public async Task UpdateRate_UpdatesExistingRate_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new CurrencyRateRepository(context);
            var rate = new CurrencyRate
            {
                Id = Guid.NewGuid(),
                BaseCurrency = "USD",
                TargetCurrency = "EUR",
                Rate = 0.85m,
                EffectiveDate = DateTime.UtcNow.AddDays(-1)
            };
            await context.CurrencyRates.AddAsync(rate);
            await context.SaveChangesAsync();

            var newDate = DateTime.UtcNow;

            // Act
            var result = await repository.UpdateRateAsync("USD", "EUR", 0.86m, newDate);

            // Assert
            Assert.Equal(rate.Id, result.Id);
            Assert.Equal(0.86m, result.Rate);
            Assert.Equal(newDate, result.EffectiveDate);
        }

        [Fact]
        public async Task UpdateRate_CreatesNewRate_WhenDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new CurrencyRateRepository(context);
            var date = DateTime.UtcNow;

            // Act
            var result = await repository.UpdateRateAsync("USD", "EUR", 0.85m, date);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("USD", result.BaseCurrency);
            Assert.Equal("EUR", result.TargetCurrency);
            Assert.Equal(0.85m, result.Rate);
            Assert.Equal(date, result.EffectiveDate);

            var savedRate = await context.CurrencyRates.FindAsync(result.Id);
            Assert.NotNull(savedRate);
        }
    }
}
