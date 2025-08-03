using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;

namespace MultiCurrencyWallets.Repository
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<IEnumerable<Wallet>> GetUserWalletsAsync(Guid userId)
        {
            var user = await GetByIdAsync(userId);
            if (user == null)
                return Enumerable.Empty<Wallet>();

            return await _context.Wallets
                .Where(w => user.WalletIds.Contains(w.Id))
                .ToListAsync();
        }
    }
}
