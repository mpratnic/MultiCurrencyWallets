using Moq;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services;
using MultiCurrencyWallets.Services.Interfaces;
using Xunit;

namespace MultiCurrencyWallets.Tests.Services
{
    public class WalletServiceTests
    {
        private readonly Mock<IWalletRepository> _walletRepositoryMock;
        private readonly Mock<ITransactionService> _transactionServiceMock;
        private readonly Mock<ICurrencyRateService> _currencyRateServiceMock;
        private readonly Mock<IBrokerService> _brokerServiceMock;
        private readonly Mock<IWalletCurrencyService> _walletCurrencyServiceMock;
        private readonly WalletService _walletService;

        public WalletServiceTests()
        {
            _walletRepositoryMock = new Mock<IWalletRepository>();
            _transactionServiceMock = new Mock<ITransactionService>();
            _currencyRateServiceMock = new Mock<ICurrencyRateService>();
            _brokerServiceMock = new Mock<IBrokerService>();
            _walletCurrencyServiceMock = new Mock<IWalletCurrencyService>();

            _walletService = new WalletService(
                _walletRepositoryMock.Object,
                _transactionServiceMock.Object,
                _currencyRateServiceMock.Object,
                _brokerServiceMock.Object,
                _walletCurrencyServiceMock.Object
            );
        }

        [Fact]
        public async Task CreateWallet_CreatesNewWallet()
        {
            // Arrange
            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                Name = "Test Wallet",
                Description = "Test Description"
            };
            _walletRepositoryMock.Setup(r => r.AddAsync(wallet))
                .ReturnsAsync(wallet);

            // Act
            var result = await _walletService.CreateWalletAsync(wallet);

            // Assert
            Assert.Equal(wallet.Id, result.Id);
            Assert.Equal(wallet.Name, result.Name);
            _walletRepositoryMock.Verify(r => r.AddAsync(wallet), Times.Once);
        }

        [Fact]
        public async Task UpdateWallet_ThrowsException_WhenWalletNotFound()
        {
            // Arrange
            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                Name = "Test Wallet",
                Description = "Test Description"
            };
            _walletRepositoryMock.Setup(r => r.GetByIdAsync(wallet.Id))
                .ReturnsAsync((Wallet?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _walletService.UpdateWalletAsync(wallet)
            );
        }

        [Fact]
        public async Task UpdateWallet_UpdatesWallet_WhenFound()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var existingWallet = new Wallet
            {
                Id = walletId,
                Name = "Old Name",
                Description = "Old Description"
            };
            var updateWallet = new Wallet
            {
                Id = walletId,
                Name = "New Name",
                Description = "New Description"
            };

            _walletRepositoryMock.Setup(r => r.GetByIdAsync(walletId))
                .ReturnsAsync(existingWallet);
            _walletRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Wallet>()))
                .ReturnsAsync((Wallet w) => w);

            // Act
            var result = await _walletService.UpdateWalletAsync(updateWallet);

            // Assert
            Assert.Equal(updateWallet.Name, result.Name);
            Assert.Equal(updateWallet.Description, result.Description);
            _walletRepositoryMock.Verify(r => r.UpdateAsync(It.Is<Wallet>(
                w => w.Name == updateWallet.Name && w.Description == updateWallet.Description
            )), Times.Once);
        }

        [Fact]
        public async Task DeleteWallet_ReturnsFalse_WhenWalletNotFound()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            _walletRepositoryMock.Setup(r => r.ExistsAsync(walletId))
                .ReturnsAsync(false);

            // Act
            var result = await _walletService.DeleteWalletAsync(walletId);

            // Assert
            Assert.False(result);
            _walletRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
        }

        [Fact]
        public async Task DeleteWallet_DeletesWallet_WhenFound()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            _walletRepositoryMock.Setup(r => r.ExistsAsync(walletId))
                .ReturnsAsync(true);
            _walletRepositoryMock.Setup(r => r.DeleteAsync(walletId))
                .ReturnsAsync(true);

            // Act
            var result = await _walletService.DeleteWalletAsync(walletId);

            // Assert
            Assert.True(result);
            _walletRepositoryMock.Verify(r => r.DeleteAsync(walletId), Times.Once);
        }

        [Fact]
        public async Task SupplyWallet_ThrowsException_WhenAmountNotPositive()
        {
            // Arrange
            var walletId = Guid.NewGuid();

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _walletService.SupplyWalletAsync(walletId, 0, "USD")
            );

            await Assert.ThrowsAsync<ArgumentException>(
                () => _walletService.SupplyWalletAsync(walletId, -100, "USD")
            );
        }

        [Fact]
        public async Task SupplyWallet_ThrowsException_WhenWalletNotFound()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            _walletRepositoryMock.Setup(r => r.GetByIdAsync(walletId))
                .ReturnsAsync((Wallet?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _walletService.SupplyWalletAsync(walletId, 100, "USD")
            );
        }

        [Fact]
        public async Task SupplyWallet_CreatesNewWalletCurrency_WhenDoesntExist()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var wallet = new Wallet { Id = walletId, Name = "Test Wallet" };
            var broker = new Broker { Id = Guid.NewGuid(), Name = "Test Broker", TodayDate = DateTime.UtcNow };
            var walletCurrency = new WalletCurrency { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD" };

            _walletRepositoryMock.Setup(r => r.GetByIdAsync(walletId))
                .ReturnsAsync(wallet);
            _brokerServiceMock.Setup(s => s.GetDefaultBrokerAsync())
                .ReturnsAsync(broker);
            _walletCurrencyServiceMock.Setup(s => s.GetWalletCurrencyAsync(walletId, "USD"))
                .ReturnsAsync((WalletCurrency?)null);
            _walletCurrencyServiceMock.Setup(s => s.AddWalletCurrencyAsync(walletId, "USD"))
                .ReturnsAsync(walletCurrency);

            // Act
            await _walletService.SupplyWalletAsync(walletId, 100, "USD");

            // Assert
            _walletCurrencyServiceMock.Verify(s => s.AddWalletCurrencyAsync(walletId, "USD"), Times.Once);
            _transactionServiceMock.Verify(s => s.CreateTransactionAsync(It.Is<Transaction>(
                t => t.WalletId == walletId && t.Amount == 100 && t.Currency == "USD"
            )), Times.Once);
            _walletCurrencyServiceMock.Verify(s => s.AdjustBalanceAsync(walletCurrency.Id, 100), Times.Once);
        }

        [Fact]
        public async Task SupplyWallet_UsesExistingWalletCurrency_WhenExists()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var wallet = new Wallet { Id = walletId, Name = "Test Wallet" };
            var broker = new Broker { Id = Guid.NewGuid(), Name = "Test Broker", TodayDate = DateTime.UtcNow };
            var walletCurrency = new WalletCurrency { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD" };

            _walletRepositoryMock.Setup(r => r.GetByIdAsync(walletId))
                .ReturnsAsync(wallet);
            _brokerServiceMock.Setup(s => s.GetDefaultBrokerAsync())
                .ReturnsAsync(broker);
            _walletCurrencyServiceMock.Setup(s => s.GetWalletCurrencyAsync(walletId, "USD"))
                .ReturnsAsync(walletCurrency);

            // Act
            await _walletService.SupplyWalletAsync(walletId, 100, "USD");

            // Assert
            _walletCurrencyServiceMock.Verify(s => s.AddWalletCurrencyAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
            _transactionServiceMock.Verify(s => s.CreateTransactionAsync(It.Is<Transaction>(
                t => t.WalletId == walletId && t.Amount == 100 && t.Currency == "USD"
            )), Times.Once);
            _walletCurrencyServiceMock.Verify(s => s.AdjustBalanceAsync(walletCurrency.Id, 100), Times.Once);
        }
    }
}
