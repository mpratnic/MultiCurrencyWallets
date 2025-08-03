using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Services.Interfaces
{
    public interface IWalletCurrencyService
    {
        Task<WalletCurrency> AddWalletCurrencyAsync(Guid walletId, string currency);
        Task<WalletCurrency?> GetWalletCurrencyAsync(Guid walletId, string currency);
        Task<IEnumerable<WalletCurrency>> GetWalletCurrenciesAsync(Guid walletId);
        Task<decimal> GetBalanceAsync(Guid walletCurrencyId);
        Task<WalletCurrency> UpdateBalanceAsync(Guid walletCurrencyId, decimal newBalance);
        Task<WalletCurrency> AdjustBalanceAsync(Guid walletCurrencyId, decimal amount);
        Task<bool> HasSufficientBalanceAsync(Guid walletCurrencyId, decimal amount);
    }
}
