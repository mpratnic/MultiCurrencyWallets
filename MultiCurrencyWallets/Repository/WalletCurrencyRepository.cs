using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;

namespace MultiCurrencyWallets.Repository
{
    public class WalletCurrencyRepository : GenericRepository<WalletCurrency>, IWalletCurrencyRepository
    {
        public WalletCurrencyRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<WalletCurrency?> GetByWalletAndCurrencyAsync(Guid walletId, string currency)
        {
            return await base._context.Set<WalletCurrency>()
                .FirstOrDefaultAsync(wc => wc.WalletId == walletId && wc.Currency == currency);
        }

        public async Task<bool> UpdateBalanceAsync(Guid id, decimal amount)
        {
            var walletCurrency = await base._context.Set<WalletCurrency>()
                .FirstOrDefaultAsync(wc => wc.Id == id);

            if (walletCurrency == null)
                return false;

            walletCurrency.Balance = amount;
            await base._context.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetBalanceAsync(Guid id)
        {
            var walletCurrency = await base._context.Set<WalletCurrency>()
                .FirstOrDefaultAsync(wc => wc.Id == id);

            return walletCurrency?.Balance ?? 0;
        }

        public async Task<IEnumerable<WalletCurrency>> GetByWalletIdAsync(Guid walletId)
        {
            return await base._context.Set<WalletCurrency>()
                .Where(wc => wc.WalletId == walletId)
                .ToListAsync();
        }
    }
}
