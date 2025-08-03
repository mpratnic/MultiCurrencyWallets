using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<Transaction> CreateTransactionAsync(Transaction transaction);
        Task<Transaction?> GetTransactionByIdAsync(Guid id);
        Task<IEnumerable<Transaction>> GetWalletTransactionsAsync(Guid walletId);
        Task<IEnumerable<Transaction>> GetWalletCurrencyTransactionsAsync(Guid walletId, string currency);
        Task<decimal> GetWalletBalanceAsync(Guid walletId, string currency);
    }
}
