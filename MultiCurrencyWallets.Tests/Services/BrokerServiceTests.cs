using Microsoft.Extensions.Options;
using Moq;
using MultiCurrencyWallets.Configuration;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services;
using Xunit;

namespace MultiCurrencyWallets.Tests.Services
{
    public class BrokerServiceTests
    {
        private readonly Mock<IBrokerRepository> _brokerRepositoryMock;
        private readonly Mock<IOptions<BrokerOptions>> _brokerOptionsMock;
        private readonly BrokerService _brokerService;
        private readonly BrokerOptions _brokerOptions;

        public BrokerServiceTests()
        {
            _brokerRepositoryMock = new Mock<IBrokerRepository>();
            _brokerOptions = new BrokerOptions { DefaultBrokerName = "Default Broker" };
            _brokerOptionsMock = new Mock<IOptions<BrokerOptions>>();
            _brokerOptionsMock.Setup(x => x.Value).Returns(_brokerOptions);
            
            _brokerService = new BrokerService(
                _brokerRepositoryMock.Object,
                _brokerOptionsMock.Object
            );
        }

        [Fact]
        public async Task CreateBroker_ThrowsException_WhenNameExists()
        {
            // Arrange
            var broker = new Broker { Name = "Test Broker", BaseCurrency = "USD" };
            _brokerRepositoryMock.Setup(r => r.GetByNameAsync("Test Broker"))
                .ReturnsAsync(new Broker { Id = Guid.NewGuid(), Name = "Test Broker" });

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _brokerService.CreateBrokerAsync(broker)
            );
        }

        [Fact]
        public async Task CreateBroker_CreatesBroker_WhenValid()
        {
            // Arrange
            var broker = new Broker
            {
                Id = Guid.NewGuid(),
                Name = "Test Broker",
                BaseCurrency = "USD",
                Description = "Test Description"
            };

            _brokerRepositoryMock.Setup(r => r.GetByNameAsync("Test Broker"))
                .ReturnsAsync((Broker?)null);
            _brokerRepositoryMock.Setup(r => r.AddAsync(broker))
                .ReturnsAsync(broker);

            // Act
            var result = await _brokerService.CreateBrokerAsync(broker);

            // Assert
            Assert.Equal(broker.Id, result.Id);
            Assert.Equal(broker.Name, result.Name);
            _brokerRepositoryMock.Verify(r => r.AddAsync(broker), Times.Once);
        }

        [Fact]
        public async Task UpdateBroker_ThrowsException_WhenBrokerNotFound()
        {
            // Arrange
            var broker = new Broker { Id = Guid.NewGuid(), Name = "Test Broker" };
            _brokerRepositoryMock.Setup(r => r.GetByIdAsync(broker.Id))
                .ReturnsAsync((Broker?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _brokerService.UpdateBrokerAsync(broker)
            );
        }

        [Fact]
        public async Task UpdateBroker_ThrowsException_WhenNewNameExists()
        {
            // Arrange
            var brokerId = Guid.NewGuid();
            var existingBroker = new Broker
            {
                Id = brokerId,
                Name = "Old Name",
                BaseCurrency = "USD"
            };
            var updateBroker = new Broker
            {
                Id = brokerId,
                Name = "Existing Name",
                BaseCurrency = "USD"
            };

            _brokerRepositoryMock.Setup(r => r.GetByIdAsync(brokerId))
                .ReturnsAsync(existingBroker);
            _brokerRepositoryMock.Setup(r => r.GetByNameAsync("Existing Name"))
                .ReturnsAsync(new Broker { Id = Guid.NewGuid(), Name = "Existing Name" });

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _brokerService.UpdateBrokerAsync(updateBroker)
            );
        }

        [Fact]
        public async Task UpdateBroker_UpdatesBroker_WhenValid()
        {
            // Arrange
            var brokerId = Guid.NewGuid();
            var existingBroker = new Broker
            {
                Id = brokerId,
                Name = "Old Name",
                BaseCurrency = "USD",
                Description = "Old Description"
            };
            var updateBroker = new Broker
            {
                Id = brokerId,
                Name = "New Name",
                BaseCurrency = "EUR",
                Description = "New Description"
            };

            _brokerRepositoryMock.Setup(r => r.GetByIdAsync(brokerId))
                .ReturnsAsync(existingBroker);
            _brokerRepositoryMock.Setup(r => r.GetByNameAsync("New Name"))
                .ReturnsAsync((Broker?)null);
            _brokerRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Broker>()))
                .ReturnsAsync((Broker b) => b);

            // Act
            var result = await _brokerService.UpdateBrokerAsync(updateBroker);

            // Assert
            Assert.Equal("New Name", result.Name);
            Assert.Equal("EUR", result.BaseCurrency);
            Assert.Equal("New Description", result.Description);
        }

        [Fact]
        public async Task GetDefaultBroker_ThrowsException_WhenNameNotConfigured()
        {
            // Arrange
            var options = new BrokerOptions { DefaultBrokerName = "" };
            var optionsMock = new Mock<IOptions<BrokerOptions>>();
            optionsMock.Setup(x => x.Value).Returns(options);
            var service = new BrokerService(_brokerRepositoryMock.Object, optionsMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.GetDefaultBrokerAsync()
            );
        }

        [Fact]
        public async Task GetDefaultBroker_ReturnsBroker_WhenExists()
        {
            // Arrange
            var defaultBroker = new Broker
            {
                Id = Guid.NewGuid(),
                Name = "Default Broker",
                BaseCurrency = "USD"
            };

            _brokerRepositoryMock.Setup(r => r.GetByNameAsync("Default Broker"))
                .ReturnsAsync(defaultBroker);

            // Act
            var result = await _brokerService.GetDefaultBrokerAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Default Broker", result.Name);
        }

        [Fact]
        public async Task GetBrokersByBaseCurrency_ReturnsBrokers()
        {
            // Arrange
            var brokers = new[]
            {
                new Broker { Id = Guid.NewGuid(), Name = "Broker 1", BaseCurrency = "USD" },
                new Broker { Id = Guid.NewGuid(), Name = "Broker 2", BaseCurrency = "USD" }
            };

            _brokerRepositoryMock.Setup(r => r.GetByBaseCurrencyAsync("USD"))
                .ReturnsAsync(brokers);

            // Act
            var result = await _brokerService.GetBrokersByBaseCurrencyAsync("USD");

            // Assert
            Assert.Equal(2, result.Count());
            Assert.All(result, b => Assert.Equal("USD", b.BaseCurrency));
        }

        [Fact]
        public async Task DeleteBroker_ReturnsFalse_WhenBrokerNotFound()
        {
            // Arrange
            var brokerId = Guid.NewGuid();
            _brokerRepositoryMock.Setup(r => r.ExistsAsync(brokerId))
                .ReturnsAsync(false);

            // Act
            var result = await _brokerService.DeleteBrokerAsync(brokerId);

            // Assert
            Assert.False(result);
            _brokerRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
        }

        [Fact]
        public async Task DeleteBroker_DeletesBroker_WhenExists()
        {
            // Arrange
            var brokerId = Guid.NewGuid();
            _brokerRepositoryMock.Setup(r => r.ExistsAsync(brokerId))
                .ReturnsAsync(true);
            _brokerRepositoryMock.Setup(r => r.DeleteAsync(brokerId))
                .ReturnsAsync(true);

            // Act
            var result = await _brokerService.DeleteBrokerAsync(brokerId);

            // Assert
            Assert.True(result);
            _brokerRepositoryMock.Verify(r => r.DeleteAsync(brokerId), Times.Once);
        }
    }
}
