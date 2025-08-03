using Moq;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services;
using MultiCurrencyWallets.Services.Interfaces;
using Xunit;

namespace MultiCurrencyWallets.Tests.Services
{
    public class WalletCurrencyServiceTests
    {
        private readonly Mock<IWalletCurrencyRepository> _walletCurrencyRepositoryMock;
        private readonly Mock<IWalletRepository> _walletRepositoryMock;
        private readonly WalletCurrencyService _walletCurrencyService;

        public WalletCurrencyServiceTests()
        {
            _walletCurrencyRepositoryMock = new Mock<IWalletCurrencyRepository>();
            _walletRepositoryMock = new Mock<IWalletRepository>();
            _walletCurrencyService = new WalletCurrencyService(
                _walletCurrencyRepositoryMock.Object,
                _walletRepositoryMock.Object
            );
        }

        [Fact]
        public async Task AddWalletCurrency_ThrowsException_WhenWalletNotFound()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            _walletRepositoryMock.Setup(s => s.GetByIdAsync(walletId))
                .ReturnsAsync((Wallet?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _walletCurrencyService.AddWalletCurrencyAsync(walletId, "PLN")
            );
        }

        [Fact]
        public async Task AddWalletCurrency_ThrowsException_WhenCurrencyExists()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var wallet = new Wallet { Id = walletId, Name = "Test Wallet" };
            var existingCurrency = new WalletCurrency { Id = Guid.NewGuid(), WalletId = walletId, Currency = "PLN" };

            _walletRepositoryMock.Setup(s => s.GetByIdAsync(walletId))
                .ReturnsAsync(wallet);
            _walletCurrencyRepositoryMock.Setup(r => r.GetByWalletAndCurrencyAsync(walletId, "PLN"))
                .ReturnsAsync(existingCurrency);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _walletCurrencyService.AddWalletCurrencyAsync(walletId, "PLN")
            );
        }

        [Fact]
        public async Task AddWalletCurrency_CreatesNewCurrency_WhenValid()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var wallet = new Wallet { Id = walletId, Name = "Test Wallet" };
            var newCurrency = new WalletCurrency
            {
                Id = Guid.NewGuid(),
                WalletId = walletId,
                Currency = "PLN",
                Balance = 0
            };

            _walletRepositoryMock.Setup(s => s.GetByIdAsync(walletId))
                .ReturnsAsync(wallet);
            _walletCurrencyRepositoryMock.Setup(r => r.GetByWalletAndCurrencyAsync(walletId, "PLN"))
                .ReturnsAsync((WalletCurrency?)null);
            _walletCurrencyRepositoryMock.Setup(r => r.AddAsync(It.IsAny<WalletCurrency>()))
                .ReturnsAsync(newCurrency);

            // Act
            var result = await _walletCurrencyService.AddWalletCurrencyAsync(walletId, "PLN");

            // Assert
            Assert.Equal(newCurrency.Id, result.Id);
            Assert.Equal(walletId, result.WalletId);
            Assert.Equal("PLN", result.Currency);
            Assert.Equal(0, result.Balance);
        }

        [Fact]
        public async Task UpdateBalance_ThrowsException_WhenNegativeBalance()
        {
            // Arrange
            var walletCurrencyId = Guid.NewGuid();

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _walletCurrencyService.UpdateBalanceAsync(walletCurrencyId, -100)
            );
        }

        [Fact]
        public async Task UpdateBalance_ThrowsException_WhenWalletCurrencyNotFound()
        {
            // Arrange
            var walletCurrencyId = Guid.NewGuid();
            _walletCurrencyRepositoryMock.Setup(r => r.GetByIdAsync(walletCurrencyId))
                .ReturnsAsync((WalletCurrency?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _walletCurrencyService.UpdateBalanceAsync(walletCurrencyId, 100)
            );
        }

        [Fact]
        public async Task UpdateBalance_UpdatesBalance_WhenValid()
        {
            // Arrange
            var walletCurrencyId = Guid.NewGuid();
            var walletCurrency = new WalletCurrency
            {
                Id = walletCurrencyId,
                WalletId = Guid.NewGuid(),
                Currency = "PLN",
                Balance = 100
            };

            _walletCurrencyRepositoryMock.Setup(r => r.GetByIdAsync(walletCurrencyId))
                .ReturnsAsync(walletCurrency);
            _walletCurrencyRepositoryMock.Setup(r => r.UpdateBalanceAsync(walletCurrencyId, 200))
                .ReturnsAsync(true);

            var updatedWalletCurrency = walletCurrency;
            updatedWalletCurrency.Balance = 200;
            _walletCurrencyRepositoryMock.Setup(r => r.GetByIdAsync(walletCurrencyId))
                .ReturnsAsync(updatedWalletCurrency);

            // Act
            var result = await _walletCurrencyService.UpdateBalanceAsync(walletCurrencyId, 200);

            // Assert
            Assert.Equal(200, result.Balance);
        }

        [Fact]
        public async Task AdjustBalance_ThrowsException_WhenWalletCurrencyNotFound()
        {
            // Arrange
            var walletCurrencyId = Guid.NewGuid();
            _walletCurrencyRepositoryMock.Setup(r => r.GetByIdAsync(walletCurrencyId))
                .ReturnsAsync((WalletCurrency?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _walletCurrencyService.AdjustBalanceAsync(walletCurrencyId, 100)
            );
        }

        [Fact]
        public async Task AdjustBalance_ThrowsException_WhenInsufficientBalance()
        {
            // Arrange
            var walletCurrencyId = Guid.NewGuid();
            var walletCurrency = new WalletCurrency
            {
                Id = walletCurrencyId,
                WalletId = Guid.NewGuid(),
                Currency = "PLN",
                Balance = 50
            };

            _walletCurrencyRepositoryMock.Setup(r => r.GetByIdAsync(walletCurrencyId))
                .ReturnsAsync(walletCurrency);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _walletCurrencyService.AdjustBalanceAsync(walletCurrencyId, -100)
            );
        }

        [Fact]
        public async Task AdjustBalance_AdjustsBalance_WhenValid()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var walletCurrencyId = Guid.NewGuid();
            var initialWalletCurrency = new WalletCurrency
            {
                Id = walletCurrencyId,
                WalletId = walletId,
                Currency = "PLN",
                Balance = 100m
            };

            var updatedWalletCurrency = new WalletCurrency
            {
                Id = walletCurrencyId,
                WalletId = walletId,
                Currency = "PLN",
                Balance = 150m
            };

            // Track the number of calls to GetByIdAsync to return different results
            var getByIdCallCount = 0;
            _walletCurrencyRepositoryMock
                .Setup(r => r.GetByIdAsync(walletCurrencyId))
                .ReturnsAsync(() =>
                {
                    getByIdCallCount++;
                    // First call returns initial state, subsequent calls return updated state
                    return getByIdCallCount == 1 ? initialWalletCurrency : updatedWalletCurrency;
                });

            _walletCurrencyRepositoryMock.Setup(r => r.UpdateBalanceAsync(walletCurrencyId, 150m))
                .ReturnsAsync(true);
            
            // Act
            var result = await _walletCurrencyService.AdjustBalanceAsync(walletCurrencyId, 50m);

            // Assert
            Assert.Equal(150m, result.Balance);
        }

        [Fact]
        public async Task HasSufficientBalance_ReturnsFalse_WhenInsufficientBalance()
        {
            // Arrange
            var walletCurrencyId = Guid.NewGuid();
            _walletCurrencyRepositoryMock.Setup(r => r.GetBalanceAsync(walletCurrencyId))
                .ReturnsAsync(50m);

            // Act
            var result = await _walletCurrencyService.HasSufficientBalanceAsync(walletCurrencyId, 100m);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task HasSufficientBalance_ReturnsTrue_WhenSufficientBalance()
        {
            // Arrange
            var walletCurrencyId = Guid.NewGuid();
            _walletCurrencyRepositoryMock.Setup(r => r.GetBalanceAsync(walletCurrencyId))
                .ReturnsAsync(150m);

            // Act
            var result = await _walletCurrencyService.HasSufficientBalanceAsync(walletCurrencyId, 100m);

            // Assert
            Assert.True(result);
        }
    }
}
