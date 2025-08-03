using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Services
{
    public class WalletCurrencyService : IWalletCurrencyService
    {
        private readonly IWalletCurrencyRepository _walletCurrencyRepository;
        private readonly IWalletRepository _walletRepository;

        public WalletCurrencyService(
            IWalletCurrencyRepository walletCurrencyRepository,
            IWalletRepository walletRepository)
        {
            _walletCurrencyRepository = walletCurrencyRepository;
            _walletRepository = walletRepository;
        }

        public async Task<WalletCurrency> AddWalletCurrencyAsync(Guid walletId, string currency)
        {
            // Verify wallet exists
            var wallet = await _walletRepository.GetByIdAsync(walletId);
            if (wallet == null)
                throw new KeyNotFoundException($"Wallet with ID {walletId} not found");

            // Check if currency already exists for this wallet
            var existingCurrency = await _walletCurrencyRepository.GetByWalletAndCurrencyAsync(walletId, currency);
            if (existingCurrency != null)
                throw new InvalidOperationException($"Currency {currency} already exists in wallet {walletId}");

            var walletCurrency = new WalletCurrency
            {
                WalletId = walletId,
                Currency = currency,
                Balance = 0
            };

            return await _walletCurrencyRepository.AddAsync(walletCurrency);
        }

        public async Task<WalletCurrency?> GetWalletCurrencyAsync(Guid walletId, string currency)
        {
            return await _walletCurrencyRepository.GetByWalletAndCurrencyAsync(walletId, currency);
        }

        public async Task<IEnumerable<WalletCurrency>> GetWalletCurrenciesAsync(Guid walletId)
        {
            return await _walletCurrencyRepository.GetByWalletIdAsync(walletId);
        }

        public async Task<decimal> GetBalanceAsync(Guid walletCurrencyId)
        {
            return await _walletCurrencyRepository.GetBalanceAsync(walletCurrencyId);
        }

        public async Task<WalletCurrency> UpdateBalanceAsync(Guid walletCurrencyId, decimal newBalance)
        {
            if (newBalance < 0)
                throw new InvalidOperationException("Balance cannot be negative");

            var walletCurrency = await _walletCurrencyRepository.GetByIdAsync(walletCurrencyId);
            if (walletCurrency == null)
                throw new KeyNotFoundException($"WalletCurrency with ID {walletCurrencyId} not found");

            var success = await _walletCurrencyRepository.UpdateBalanceAsync(walletCurrencyId, newBalance);
            if (!success)
                throw new InvalidOperationException($"Failed to update balance for WalletCurrency {walletCurrencyId}");

            return await _walletCurrencyRepository.GetByIdAsync(walletCurrencyId) 
                ?? throw new InvalidOperationException("Failed to retrieve updated WalletCurrency");
        }

        public async Task<WalletCurrency> AdjustBalanceAsync(Guid walletCurrencyId, decimal amount)
        {
            var walletCurrency = await _walletCurrencyRepository.GetByIdAsync(walletCurrencyId);
            if (walletCurrency == null)
                throw new KeyNotFoundException($"WalletCurrency with ID {walletCurrencyId} not found");

            var newBalance = walletCurrency.Balance + amount;
            if (newBalance < 0)
                throw new InvalidOperationException("Insufficient balance for adjustment");

            return await UpdateBalanceAsync(walletCurrencyId, newBalance);
        }

        public async Task<bool> HasSufficientBalanceAsync(Guid walletCurrencyId, decimal amount)
        {
            var balance = await GetBalanceAsync(walletCurrencyId);
            return balance >= amount;
        }
    }
}
