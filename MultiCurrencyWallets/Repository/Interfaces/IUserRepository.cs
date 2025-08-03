using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Repository.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<User?> GetByEmailAsync(string email);
        Task<IEnumerable<Wallet>> GetUserWalletsAsync(Guid userId);
    }
}
