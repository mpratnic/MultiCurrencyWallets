using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Services.Interfaces
{
    public interface IWalletService
    {
        Task<Wallet> CreateWalletAsync(Wallet wallet);
        Task<Wallet?> GetWalletByIdAsync(Guid id);
        Task<IEnumerable<Wallet>> GetAllWalletsAsync();
        Task<Wallet> UpdateWalletAsync(Wallet wallet);
        Task<bool> DeleteWalletAsync(Guid id);
        Task SupplyWalletAsync(Guid walletId, decimal amount, string currency, string description = "Wallet supply");
        Task WithdrawFromWalletAsync(Guid walletId, decimal amount, string currency, string description = "Wallet withdrawal");
        Task ExchangeCurrencyAsync(
            Guid walletId, 
            decimal amount, 
            string fromCurrency, 
            string toCurrency, 
            string description = "Currency exchange");
    }
}
