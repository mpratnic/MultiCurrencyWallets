using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository;
using Xunit;

namespace MultiCurrencyWallets.Tests.Repository
{
    public class WalletRepositoryTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetById_ReturnsWallet_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletRepository(context);
            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                Name = "Test Wallet",
                Description = "Test Description"
            };
            await context.Wallets.AddAsync(wallet);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetByIdAsync(wallet.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(wallet.Id, result.Id);
            Assert.Equal(wallet.Name, result.Name);
            Assert.Equal(wallet.Description, result.Description);
        }

        [Fact]
        public async Task GetById_ReturnsNull_WhenDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletRepository(context);

            // Act
            var result = await repository.GetByIdAsync(Guid.NewGuid());

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAll_ReturnsAllWallets()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletRepository(context);
            var wallets = new[]
            {
                new Wallet 
                { 
                    Id = Guid.NewGuid(),
                    Name = "Wallet 1",
                    Description = "Description 1"
                },
                new Wallet 
                { 
                    Id = Guid.NewGuid(),
                    Name = "Wallet 2",
                    Description = "Description 2"
                }
            };
            await context.Wallets.AddRangeAsync(wallets);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, w => w.Name == "Wallet 1");
            Assert.Contains(result, w => w.Name == "Wallet 2");
        }

        [Fact]
        public async Task Add_CreatesNewWallet()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletRepository(context);
            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                Name = "New Wallet",
                Description = "New Description"
            };

            // Act
            var result = await repository.AddAsync(wallet);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(wallet.Id, result.Id);
            Assert.Equal(wallet.Name, result.Name);

            // Verify it's in the database
            var savedWallet = await context.Wallets.FindAsync(wallet.Id);
            Assert.NotNull(savedWallet);
            Assert.Equal(wallet.Description, savedWallet.Description);
        }

        [Fact]
        public async Task Update_ModifiesExistingWallet()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletRepository(context);
            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                Name = "Original Name",
                Description = "Original Description"
            };
            await context.Wallets.AddAsync(wallet);
            await context.SaveChangesAsync();

            // Modify the wallet
            wallet.Name = "Updated Name";
            wallet.Description = "Updated Description";

            // Act
            var result = await repository.UpdateAsync(wallet);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Name", result.Name);
            Assert.Equal("Updated Description", result.Description);

            // Verify changes are in the database
            var updatedWallet = await context.Wallets.FindAsync(wallet.Id);
            Assert.NotNull(updatedWallet);
            Assert.Equal("Updated Name", updatedWallet.Name);
            Assert.Equal("Updated Description", updatedWallet.Description);
        }

        [Fact]
        public async Task Delete_RemovesWallet_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletRepository(context);
            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                Name = "Test Wallet",
                Description = "Test Description"
            };
            await context.Wallets.AddAsync(wallet);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.DeleteAsync(wallet.Id);

            // Assert
            Assert.True(result);
            var deletedWallet = await context.Wallets.FindAsync(wallet.Id);
            Assert.Null(deletedWallet);
        }

        [Fact]
        public async Task Delete_ReturnsFalse_WhenDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletRepository(context);

            // Act
            var result = await repository.DeleteAsync(Guid.NewGuid());

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task Exists_ReturnsTrue_WhenExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletRepository(context);
            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                Name = "Test Wallet",
                Description = "Test Description"
            };
            await context.Wallets.AddAsync(wallet);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.ExistsAsync(wallet.Id);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task Exists_ReturnsFalse_WhenDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new WalletRepository(context);

            // Act
            var result = await repository.ExistsAsync(Guid.NewGuid());

            // Assert
            Assert.False(result);
        }
    }
}
