using System.Runtime.CompilerServices;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IWalletRepository _walletRepository;

        public UserService(IUserRepository userRepository, IWalletRepository walletRepository)
        {
            _userRepository = userRepository;
            _walletRepository = walletRepository;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            // Validate unique constraints
            if (await _userRepository.GetByUsernameAsync(user.Username) != null)
                throw new InvalidOperationException($"Username '{user.Username}' is already taken");

            if (await _userRepository.GetByEmailAsync(user.Email) != null)
                throw new InvalidOperationException($"Email '{user.Email}' is already registered");

            return await _userRepository.AddAsync(user);
        }

        public async Task<User?> GetUserByIdAsync(Guid id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _userRepository.GetByUsernameAsync(username);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetByEmailAsync(email);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            var existingUser = await _userRepository.GetByIdAsync(user.Id);
            if (existingUser == null)
                throw new KeyNotFoundException($"User with ID {user.Id} not found");

            // Check username uniqueness if changed
            if (!existingUser.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase))
            {
                var existingUsername = await _userRepository.GetByUsernameAsync(user.Username);
                if (existingUsername != null && existingUsername.Id != user.Id)
                    throw new InvalidOperationException($"Username '{user.Username}' is already taken");
            }

            // Check email uniqueness if changed
            if (!existingUser.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingEmail = await _userRepository.GetByEmailAsync(user.Email);
                if (existingEmail != null && existingEmail.Id != user.Id)
                    throw new InvalidOperationException($"Email '{user.Email}' is already registered");
            }

            return await _userRepository.UpdateAsync(user);
        }

        public async Task<bool> DeleteUserAsync(Guid id)
        {
            return await _userRepository.DeleteAsync(id);
        }

        public async Task<bool> DeactivateUserAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return false;

            user.IsActive = false;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<bool> ActivateUserAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return false;

            user.IsActive = true;
            await _userRepository.UpdateAsync(user);
            return true;
        }

        public async Task<User> AddWalletToUserAsync(Guid userId, Guid walletId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found");

            // Verify wallet exists
            var wallet = await _walletRepository.GetByIdAsync(walletId);
            if (wallet == null)
                throw new KeyNotFoundException($"Wallet with ID {walletId} not found");

            if (!user.WalletIds.Contains(walletId))
            {
                user.WalletIds.Add(walletId);
                await _userRepository.UpdateAsync(user);
            }

            return user;
        }

        public async Task<User> RemoveWalletFromUserAsync(Guid userId, Guid walletId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found");

            if (user.WalletIds.Contains(walletId))
            {
                user.WalletIds.Remove(walletId);
                await _userRepository.UpdateAsync(user);
            }

            return user;
        }

        public async Task<IEnumerable<Wallet>> GetUserWalletsAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found");

            var wallets = new List<Wallet>();
            foreach (var walletId in user.WalletIds)
            {
                var wallet = await _walletRepository.GetByIdAsync(walletId);
                if (wallet != null)
                {
                    wallets.Add(wallet);
                }
            }

            return wallets;
        }
    }
}
