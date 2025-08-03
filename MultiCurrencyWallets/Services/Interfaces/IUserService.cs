using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> CreateUserAsync(User user);
        Task<User?> GetUserByIdAsync(Guid id);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User?> GetUserByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(Guid id);
        Task<bool> DeactivateUserAsync(Guid id);
        Task<bool> ActivateUserAsync(Guid id);
        Task<User> AddWalletToUserAsync(Guid userId, Guid walletId);
        Task<User> RemoveWalletFromUserAsync(Guid userId, Guid walletId);
        Task<IEnumerable<Wallet>> GetUserWalletsAsync(Guid userId);
    }
}
