using Microsoft.EntityFrameworkCore;
using Moq;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services;
using Xunit;

namespace MultiCurrencyWallets.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IWalletRepository> _walletRepositoryMock;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _walletRepositoryMock = new Mock<IWalletRepository>();
            _userService = new UserService(_userRepositoryMock.Object, _walletRepositoryMock.Object);
        }

        [Fact]
        public async Task CreateUser_ThrowsException_WhenUsernameExists()
        {
            // Arrange
            var user = new User 
            { 
                FirstName = "Test 1",
                LastName = "Test 2",
                Username = "existinguser", 
                Email = "new@example.com" 
            };

            _userRepositoryMock.Setup(r => r.GetByUsernameAsync("existinguser"))
                .ReturnsAsync(new User 
                { 
                    Id = Guid.NewGuid(),
                    FirstName = "Test 1",
                    LastName = "Test 2",
                    Username = "existinguser",
                    Email = "new@example.com"
                });

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _userService.CreateUserAsync(user)
            );
            Assert.Contains("Username 'existinguser' is already taken", exception.Message);
        }

        [Fact]
        public async Task CreateUser_ThrowsException_WhenEmailExists()
        {
            // Arrange
            var user = new User { Username = "newuser", Email = "existing@example.com" };
            _userRepositoryMock.Setup(r => r.GetByUsernameAsync("newuser"))
                .ReturnsAsync((User?)null);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync("existing@example.com"))
                .ReturnsAsync(new User { Id = Guid.NewGuid(), Email = "existing@example.com" });

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _userService.CreateUserAsync(user)
            );
            Assert.Contains("Email 'existing@example.com' is already registered", exception.Message);
        }

        [Fact]
        public async Task CreateUser_CreatesUser_WhenValid()
        {
            // Arrange
            var user = new User 
            { 
                Id = Guid.NewGuid(),
                Username = "newuser", 
                Email = "new@example.com"
            };
            _userRepositoryMock.Setup(r => r.GetByUsernameAsync("newuser"))
                .ReturnsAsync((User?)null);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync("new@example.com"))
                .ReturnsAsync((User?)null);
            _userRepositoryMock.Setup(r => r.AddAsync(user))
                .ReturnsAsync(user);

            // Act
            var result = await _userService.CreateUserAsync(user);

            // Assert
            Assert.Equal(user.Id, result.Id);
            Assert.Equal(user.Username, result.Username);
            Assert.Equal(user.Email, result.Email);
            _userRepositoryMock.Verify(r => r.AddAsync(user), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_ThrowsException_WhenUserNotFound()
        {
            // Arrange
            var user = new User { Id = Guid.NewGuid(), Username = "user", Email = "user@example.com" };
            _userRepositoryMock.Setup(r => r.GetByIdAsync(user.Id))
                .ReturnsAsync((User?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(
                () => _userService.UpdateUserAsync(user)
            );
        }

        [Fact]
        public async Task UpdateUser_ThrowsException_WhenNewUsernameExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var existingUser = new User 
            { 
                Id = userId, 
                Username = "oldname", 
                Email = "old@example.com" 
            };
            var updateUser = new User 
            { 
                Id = userId, 
                Username = "existingname", 
                Email = "old@example.com" 
            };

            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(existingUser);
            _userRepositoryMock.Setup(r => r.GetByUsernameAsync("existingname"))
                .ReturnsAsync(new User { Id = Guid.NewGuid(), Username = "existingname" });

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _userService.UpdateUserAsync(updateUser)
            );
            Assert.Contains("Username 'existingname' is already taken", exception.Message);
        }

        [Fact]
        public async Task UpdateUser_ThrowsException_WhenNewEmailExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var existingUser = new User 
            { 
                Id = userId, 
                Username = "username", 
                Email = "old@example.com" 
            };
            var updateUser = new User 
            { 
                Id = userId, 
                Username = "username", 
                Email = "existing@example.com" 
            };

            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(existingUser);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync("existing@example.com"))
                .ReturnsAsync(new User { Id = Guid.NewGuid(), Email = "existing@example.com" });

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _userService.UpdateUserAsync(updateUser)
            );
            Assert.Contains("Email 'existing@example.com' is already registered", exception.Message);
        }

        [Fact]
        public async Task UpdateUser_UpdatesUser_WhenValid()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var existingUser = new User 
            { 
                Id = userId, 
                Username = "oldname", 
                Email = "old@example.com" 
            };
            var updateUser = new User 
            { 
                Id = userId, 
                Username = "newname", 
                Email = "new@example.com" 
            };

            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(existingUser);
            _userRepositoryMock.Setup(r => r.GetByUsernameAsync("newname"))
                .ReturnsAsync((User?)null);
            _userRepositoryMock.Setup(r => r.GetByEmailAsync("new@example.com"))
                .ReturnsAsync((User?)null);
            _userRepositoryMock.Setup(r => r.UpdateAsync(updateUser))
                .ReturnsAsync(updateUser);

            // Act
            var result = await _userService.UpdateUserAsync(updateUser);

            // Assert
            Assert.Equal(updateUser.Username, result.Username);
            Assert.Equal(updateUser.Email, result.Email);
            _userRepositoryMock.Verify(r => r.UpdateAsync(updateUser), Times.Once);
        }

        [Fact]
        public async Task DeactivateUser_ReturnsFalse_WhenUserNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _userService.DeactivateUserAsync(userId);

            // Assert
            Assert.False(result);
            _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task DeactivateUser_DeactivatesUser_WhenFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, IsActive = true };
            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(user);
            _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>()))
                .ReturnsAsync((User u) => u);

            // Act
            var result = await _userService.DeactivateUserAsync(userId);

            // Assert
            Assert.True(result);
            _userRepositoryMock.Verify(r => r.UpdateAsync(It.Is<User>(u => !u.IsActive)), Times.Once);
        }

        [Fact]
        public async Task ActivateUser_ReturnsFalse_WhenUserNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _userService.ActivateUserAsync(userId);

            // Assert
            Assert.False(result);
            _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task ActivateUser_ActivatesUser_WhenFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, IsActive = false };
            _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(user);
            _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>()))
                .ReturnsAsync((User u) => u);

            // Act
            var result = await _userService.ActivateUserAsync(userId);

            // Assert
            Assert.True(result);
            _userRepositoryMock.Verify(r => r.UpdateAsync(It.Is<User>(u => u.IsActive)), Times.Once);
        }
    }
}
