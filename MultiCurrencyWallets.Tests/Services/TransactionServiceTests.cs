using Moq;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services;
using MultiCurrencyWallets.Services.Interfaces;
using Xunit;

namespace MultiCurrencyWallets.Tests.Services
{
    public class TransactionServiceTests
    {
        private readonly Mock<ITransactionRepository> _transactionRepositoryMock;
        private readonly Mock<IWalletRepository> _walletRepositoryMock;
        private readonly Mock<IWalletCurrencyRepository> _walletCurrencyRepositoryMock;
        private readonly TransactionService _transactionService;

        public TransactionServiceTests()
        {
            _transactionRepositoryMock = new Mock<ITransactionRepository>();
            _walletRepositoryMock = new Mock<IWalletRepository>();
            _walletCurrencyRepositoryMock = new Mock<IWalletCurrencyRepository>();
            _transactionService = new TransactionService(
                _transactionRepositoryMock.Object,
                _walletRepositoryMock.Object,
                _walletCurrencyRepositoryMock.Object
            );
        }

        [Fact]
        public async Task CreateTransaction_ThrowsException_WhenWalletNotFound()
        {
            // Arrange
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                WalletId = Guid.NewGuid(),
                Currency = "USD",
                Amount = 100m
            };

            _walletRepositoryMock.Setup(s => s.GetByIdAsync(transaction.WalletId))
                .ReturnsAsync((Wallet?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _transactionService.CreateTransactionAsync(transaction)
            );
        }

        [Fact]
        public async Task CreateTransaction_CreatesNewWalletCurrency_WhenDoesNotExist()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var wallet = new Wallet { Id = walletId, Name = "Test Wallet" };
            var walletCurrency = new WalletCurrency
            {
                Id = Guid.NewGuid(),
                WalletId = walletId,
                Currency = "USD",
                Balance = 0m
            };
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                WalletId = walletId,
                Currency = "USD",
                Amount = 100m,
                TransactionDate = DateTime.UtcNow
            };

            _walletRepositoryMock.Setup(s => s.GetByIdAsync(walletId))
                .ReturnsAsync(wallet);
            _walletCurrencyRepositoryMock.Setup(s => s.GetByWalletAndCurrencyAsync(walletId, "USD"))
                .ReturnsAsync(walletCurrency);
            _walletCurrencyRepositoryMock.Setup(s => s.AddAsync(walletCurrency))
                .ReturnsAsync(walletCurrency);
            _transactionRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Transaction>()))
                .ReturnsAsync((Transaction t) => t);

            // Act
            var result = await _transactionService.CreateTransactionAsync(transaction);

            // Assert
            Assert.Equal(walletCurrency.Id, result.WalletCurrencyId);
        }

        [Fact]
        public async Task CreateTransaction_UsesExistingWalletCurrency_WhenExists()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var wallet = new Wallet { Id = walletId, Name = "Test Wallet" };
            var walletCurrency = new WalletCurrency
            {
                Id = Guid.NewGuid(),
                WalletId = walletId,
                Currency = "USD",
                Balance = 100m
            };
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                WalletId = walletId,
                Currency = "USD",
                Amount = 50m,
                TransactionDate = DateTime.UtcNow
            };

            _walletRepositoryMock.Setup(s => s.GetByIdAsync(walletId))
                .ReturnsAsync(wallet);
            _walletCurrencyRepositoryMock.Setup(s => s.GetByWalletAndCurrencyAsync(walletId, "USD"))
                .ReturnsAsync(walletCurrency);
            _transactionRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Transaction>()))
                .ReturnsAsync((Transaction t) => t);

            // Act
            var result = await _transactionService.CreateTransactionAsync(transaction);

            // Assert
            Assert.Equal(walletCurrency.Id, result.WalletCurrencyId);
        }

        [Fact]
        public async Task GetTransactionById_ReturnsTransaction_WhenExists()
        {
            // Arrange
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                WalletId = Guid.NewGuid(),
                Currency = "USD",
                Amount = 100m
            };

            _transactionRepositoryMock.Setup(r => r.GetByIdAsync(transaction.Id))
                .ReturnsAsync(transaction);

            // Act
            var result = await _transactionService.GetTransactionByIdAsync(transaction.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(transaction.Id, result.Id);
            Assert.Equal(transaction.Amount, result.Amount);
        }

        [Fact]
        public async Task GetWalletTransactions_ReturnsTransactions()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var transactions = new[]
            {
                new Transaction { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD", Amount = 100m },
                new Transaction { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD", Amount = -50m }
            };

            _transactionRepositoryMock.Setup(r => r.GetWalletTransactionsAsync(walletId))
                .ReturnsAsync(transactions);

            // Act
            var result = await _transactionService.GetWalletTransactionsAsync(walletId);

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Equal(100m, result.First().Amount);
            Assert.Equal(-50m, result.Last().Amount);
        }

        [Fact]
        public async Task GetWalletCurrencyTransactions_ReturnsTransactions()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var transactions = new[]
            {
                new Transaction { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD", Amount = 100m },
                new Transaction { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD", Amount = -50m }
            };

            _transactionRepositoryMock.Setup(r => r.GetWalletCurrencyTransactionsAsync(walletId, "USD"))
                .ReturnsAsync(transactions);

            // Act
            var result = await _transactionService.GetWalletCurrencyTransactionsAsync(walletId, "USD");

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Equal(100m, result.First().Amount);
            Assert.Equal(-50m, result.Last().Amount);
        }

        [Fact]
        public async Task GetWalletBalance_CalculatesBalance()
        {
            // Arrange
            var walletId = Guid.NewGuid();
            var transactions = new[]
            {
                new Transaction { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD", Amount = 100m },
                new Transaction { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD", Amount = -30m },
                new Transaction { Id = Guid.NewGuid(), WalletId = walletId, Currency = "USD", Amount = 50m }
            };

            _transactionRepositoryMock.Setup(r => r.GetWalletCurrencyTransactionsAsync(walletId, "USD"))
                .ReturnsAsync(transactions);

            // Act
            var result = await _transactionService.GetWalletBalanceAsync(walletId, "USD");

            // Assert
            Assert.Equal(120m, result); // 100 - 30 + 50 = 120
        }
    }
}
