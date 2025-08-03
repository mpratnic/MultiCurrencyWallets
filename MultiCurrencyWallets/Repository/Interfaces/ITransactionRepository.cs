using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Repository.Interfaces
{
    public interface ITransactionRepository : IGenericRepository<Transaction>
    {
        Task<IEnumerable<Transaction>> GetWalletTransactionsAsync(Guid walletId);
        Task<IEnumerable<Transaction>> GetWalletCurrencyTransactionsAsync(Guid walletId, string currency);
    }
}
