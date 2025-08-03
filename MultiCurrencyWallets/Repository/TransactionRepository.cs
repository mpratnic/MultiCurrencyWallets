using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;

namespace MultiCurrencyWallets.Repository
{
    public class TransactionRepository : GenericRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Transaction>> GetWalletTransactionsAsync(Guid walletId)
        {
            return await _dbSet
                .Where(t => t.WalletId == walletId)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetWalletCurrencyTransactionsAsync(Guid walletId, string currency)
        {
            return await _dbSet
                .Where(t => t.WalletId == walletId && t.Currency == currency)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }
    }
}
