using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Repository.Interfaces
{
    public interface IWalletCurrencyRepository : IGenericRepository<WalletCurrency>
    {
        Task<WalletCurrency?> GetByWalletAndCurrencyAsync(Guid walletId, string currency);
        Task<bool> UpdateBalanceAsync(Guid id, decimal amount);
        Task<decimal> GetBalanceAsync(Guid id);
        Task<IEnumerable<WalletCurrency>> GetByWalletIdAsync(Guid walletId);
    }
}
