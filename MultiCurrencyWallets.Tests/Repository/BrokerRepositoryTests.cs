using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository;
using Xunit;

namespace MultiCurrencyWallets.Tests.Repository
{
    public class BrokerRepositoryTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetByName_ReturnsBroker_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new BrokerRepository(context);
            var broker = new Broker
            {
                Id = Guid.NewGuid(),
                Name = "Test Broker",
                BaseCurrency = "PLN",
                Description = "Test Description"
            };
            
            await context.Brokers.AddAsync(broker);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetByNameAsync("Test Broker");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(broker.Id, result.Id);
            Assert.Equal(broker.Name, result.Name);
            Assert.Equal(broker.BaseCurrency, result.BaseCurrency);
        }

        [Fact]
        public async Task GetByName_ReturnsNull_WhenDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new BrokerRepository(context);

            // Act
            var result = await repository.GetByNameAsync("Nonexistent Broker");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByBaseCurrency_ReturnsBrokers_WhenExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new BrokerRepository(context);
            var brokers = new[]
            {
                new Broker
                {
                    Id = Guid.NewGuid(),
                    Name = "Test Broker 1",
                    BaseCurrency = "PLN",
                    Description = "Test Description 1"
                },
                new Broker
                {
                    Id = Guid.NewGuid(),
                    Name = "Test Broker 2",
                    BaseCurrency = "PLN",
                    Description = "Test Description 2"
                },
                new Broker
                {
                    Id = Guid.NewGuid(),
                    Name = "Test Broker 3",
                    BaseCurrency = "PLN",
                    Description = "Test Description 3"
                }
            };
            await context.Brokers.AddRangeAsync(brokers);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetByBaseCurrencyAsync("PLN");

            // Assert
            Assert.Equal(3, result.Count());
            Assert.All(result, b => Assert.Equal("PLN", b.BaseCurrency));
            Assert.Contains(result, b => b.Name == "Test Broker 1");
            Assert.Contains(result, b => b.Name == "Test Broker 2");
            Assert.Contains(result, b => b.Name == "Test Broker 3");
        }

        [Fact]
        public async Task GetByBaseCurrency_ReturnsEmpty_WhenNoneExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new BrokerRepository(context);

            // Act
            var result = await repository.GetByBaseCurrencyAsync("GBP");

            // Assert
            Assert.Empty(result);
        }
    }
}
