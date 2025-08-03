using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository;

namespace MultiCurrencyWallets.Tests.Repository
{
    public class UserRepositoryTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetByUsername_ReturnsUser_WhenUserExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new UserRepository(context);
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Test1",
                LastName = "Test2",
                Username = "testuser",
                Email = "test@example.com",
                WalletIds = new List<Guid>()
            };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetByUsernameAsync("testuser");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.Id);
            Assert.Equal(user.Email, result.Email);
            Assert.Equal(user.FirstName, result.FirstName);
            Assert.Equal(user.LastName, result.LastName);
            Assert.Equal(user.Username, result.Username);
        }

        [Fact]
        public async Task GetByUsername_ReturnsNull_WhenUserDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new UserRepository(context);

            // Act
            var result = await repository.GetByUsernameAsync("nonexistent");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByEmail_ReturnsUser_WhenUserExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new UserRepository(context);
            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Test1",
                LastName =  "Test2",
                Username = "testuser",
                Email = "test@example.com",
                WalletIds = new List<Guid>()
            };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetByEmailAsync("test@example.com");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(user.Id, result.Id);
            Assert.Equal(user.Email, result.Email);
            Assert.Equal(user.FirstName, result.FirstName);
            Assert.Equal(user.LastName, result.LastName);
            Assert.Equal(user.Username, result.Username);
        }

        [Fact]
        public async Task GetUserWallets_ReturnsEmptyList_WhenUserHasNoWallets()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new UserRepository(context);
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "testuser",
                FirstName = "Test1",
                LastName = "Test2",
                Email = "test@example.com",
                WalletIds = new List<Guid>()
            };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetUserWalletsAsync(user.Id);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetUserWallets_ReturnsWallets_WhenUserHasWallets()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var repository = new UserRepository(context);
            
            var wallet = new Wallet
            {
                Id = Guid.NewGuid(),
                Name = "Test Wallet",
                Description = "Test Description"
            };
            await context.Wallets.AddAsync(wallet);

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Test1",
                LastName = "Test2",
                Username = "testuser",
                Email = "test@example.com",
                WalletIds = new List<Guid> { wallet.Id }
            };
            await context.Users.AddAsync(user);
            await context.SaveChangesAsync();

            // Act
            var result = await repository.GetUserWalletsAsync(user.Id);

            // Assert
            Assert.Single(result);
            var resultWallet = result.First();
            Assert.Equal(wallet.Id, resultWallet.Id);
            Assert.Equal(wallet.Name, resultWallet.Name);
        }
    }
}
