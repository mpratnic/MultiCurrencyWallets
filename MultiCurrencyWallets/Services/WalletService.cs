using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Services
{
    public class WalletService : IWalletService
    {
        private readonly IWalletRepository _walletRepository;
        private readonly ITransactionService _transactionService;
        private readonly ICurrencyRateService _currencyRateService;
        private readonly IBrokerService _brokerService;
        private readonly IWalletCurrencyService _walletCurrencyService;

        public WalletService(
            IWalletRepository walletRepository,
            ITransactionService transactionService,
            ICurrencyRateService currencyRateService,
            IBrokerService brokerService,
            IWalletCurrencyService walletCurrencyService)
        {
            _walletRepository = walletRepository;
            _transactionService = transactionService;
            _currencyRateService = currencyRateService;
            _brokerService = brokerService;
            _walletCurrencyService = walletCurrencyService;
        }

        public async Task<Wallet> CreateWalletAsync(Wallet wallet)
        {
            return await _walletRepository.AddAsync(wallet);
        }

        public async Task<Wallet?> GetWalletByIdAsync(Guid id)
        {
            return await _walletRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Wallet>> GetAllWalletsAsync()
        {
            return await _walletRepository.GetAllAsync();
        }

        public async Task<Wallet> UpdateWalletAsync(Wallet wallet)
        {
            var existingWallet = await _walletRepository.GetByIdAsync(wallet.Id);
            if (existingWallet == null)
                throw new KeyNotFoundException($"Wallet with ID {wallet.Id} not found");

            existingWallet.Name = wallet.Name;
            existingWallet.Description = wallet.Description;

            return await _walletRepository.UpdateAsync(existingWallet);
        }

        public async Task<bool> DeleteWalletAsync(Guid id)
        {
            if (!await _walletRepository.ExistsAsync(id))
                return false;

            return await _walletRepository.DeleteAsync(id);
        }

        public async Task SupplyWalletAsync(Guid walletId, decimal amount, string currency, string description = "Wallet supply")
        {
            if (amount <= 0)
                throw new ArgumentException("Supply amount must be positive", nameof(amount));

            var wallet = await GetWalletByIdAsync(walletId);
            if (wallet == null)
                throw new KeyNotFoundException($"Wallet with ID {walletId} not found");

            var broker = await _brokerService.GetDefaultBrokerAsync();
            if (broker == null)
                throw new InvalidOperationException("Default broker not found");

            var walletCurrency = await _walletCurrencyService.GetWalletCurrencyAsync(walletId, currency);
            if (walletCurrency == null)
            {
                walletCurrency = await _walletCurrencyService.AddWalletCurrencyAsync(walletId, currency);
            }

            // Create a supply transaction
            var transaction = new Transaction
            {
                WalletId = walletId,
                WalletCurrencyId = walletCurrency.Id,
                Amount = amount,
                Currency = currency,
                TransactionDate = broker.TodayDate,
                Description = description
            };

            await _transactionService.CreateTransactionAsync(transaction);
            await _walletCurrencyService.AdjustBalanceAsync(walletCurrency.Id, amount); 
        }

        public async Task WithdrawFromWalletAsync(Guid walletId, decimal amount, string currency, string description = "Wallet withdrawal")
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive", nameof(amount));

            var wallet = await GetWalletByIdAsync(walletId);
            if (wallet == null)
                throw new KeyNotFoundException($"Wallet with ID {walletId} not found");

            var broker = await _brokerService.GetDefaultBrokerAsync();
            if (broker == null)
                throw new InvalidOperationException("Default broker not found");

            var walletCurrency = await _walletCurrencyService.GetWalletCurrencyAsync(walletId, currency);
            if (walletCurrency == null)
                throw new InvalidOperationException($"Currency {currency} does not exist in wallet {walletId}");

            var hasSufficientBalance = await _walletCurrencyService.HasSufficientBalanceAsync(walletCurrency.Id, amount);
            if (!hasSufficientBalance)
                throw new InvalidOperationException($"Insufficient balance. Available: {walletCurrency.Balance} {currency}, Requested: {amount} {currency}");

            // Create a withdrawal transaction (negative amount for withdrawal)
            var transaction = new Transaction
            {
                WalletId = walletId,
                WalletCurrencyId = walletCurrency.Id,
                Amount = -amount, // Negative amount for withdrawal
                Currency = currency,
                TransactionDate = broker.TodayDate,
                Description = description
            };

            await _transactionService.CreateTransactionAsync(transaction);
            await _walletCurrencyService.AdjustBalanceAsync(walletCurrency.Id, -amount);
        }

        public async Task ExchangeCurrencyAsync(
            Guid walletId,
            decimal amount,
            string fromCurrency,
            string toCurrency,
            string description = "Currency exchange")
        {
            if (amount <= 0)
                throw new ArgumentException("Exchange amount must be positive", nameof(amount));

            if (fromCurrency == toCurrency)
                throw new InvalidOperationException("Cannot exchange to the same currency");

            var wallet = await GetWalletByIdAsync(walletId);
            if (wallet == null)
                throw new KeyNotFoundException($"Wallet with ID {walletId} not found");

            var broker = await _brokerService.GetDefaultBrokerAsync();
            if (broker == null)
                throw new InvalidOperationException("Default broker not found");

            // Get or create source currency wallet
            var fromWalletCurrency = await _walletCurrencyService.GetWalletCurrencyAsync(walletId, fromCurrency);

            if (fromWalletCurrency == null)
                throw new InvalidOperationException($"Source currency {fromCurrency} does not exist in wallet {walletId}");

            if (fromWalletCurrency.Balance < amount)
                throw new InvalidOperationException($"Insufficient balance. Available: {fromWalletCurrency.Balance} {fromCurrency}, Requested: {amount} {fromCurrency}");

            // Calculate conversion amount using currency rate service
            var convertedAmount = await _currencyRateService.ConvertAmountAsync(amount, fromCurrency, toCurrency);

            // Get or create destination currency wallet
            var toWalletCurrency = await _walletCurrencyService.GetWalletCurrencyAsync(walletId, toCurrency);
            if (toWalletCurrency == null)
            {
                toWalletCurrency = await _walletCurrencyService.AddWalletCurrencyAsync(walletId, toCurrency);
            }

            // Create withdrawal transaction for source currency
            var withdrawalTransaction = new Transaction
            {
                WalletId = walletId,
                WalletCurrencyId = fromWalletCurrency.Id,
                Amount = -amount,
                Currency = fromCurrency,
                TransactionDate = broker.TodayDate,
                Description = $"{description} (from {fromCurrency})"
            };
            await _transactionService.CreateTransactionAsync(withdrawalTransaction);

            // Create deposit transaction for destination currency
            var depositTransaction = new Transaction
            {
                WalletId = walletId,
                WalletCurrencyId = toWalletCurrency.Id,
                Amount = convertedAmount,
                Currency = toCurrency,
                TransactionDate = broker.TodayDate,
                Description = $"{description} (to {toCurrency})"
            };
            await _transactionService.CreateTransactionAsync(depositTransaction);

            await _walletCurrencyService.AdjustBalanceAsync(fromWalletCurrency.Id, -amount);
            await _walletCurrencyService.AdjustBalanceAsync(toWalletCurrency.Id, convertedAmount);
        }
    }
}
