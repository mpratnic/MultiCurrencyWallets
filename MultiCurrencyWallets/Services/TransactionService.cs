using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IWalletRepository _walletRepository;
        private readonly IWalletCurrencyRepository _walletCurrencyRepository;

        public TransactionService(
            ITransactionRepository transactionRepository,
            IWalletRepository walletRepository,
            IWalletCurrencyRepository walletCurrencyRepository)
        {
            _transactionRepository = transactionRepository;
            _walletRepository = walletRepository;
            _walletCurrencyRepository = walletCurrencyRepository;
        }

        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            var wallet = await _walletRepository.GetByIdAsync(transaction.WalletId);
            if (wallet == null)
                throw new KeyNotFoundException($"Wallet with ID {transaction.WalletId} not found");

            var walletCurrency = await _walletCurrencyRepository.GetByWalletAndCurrencyAsync(transaction.WalletId, transaction.Currency);            
            if (walletCurrency == null)
                throw new KeyNotFoundException($"Wallet currency with wallet ID {transaction.WalletId} and currency {transaction.Currency} not found");

            transaction.WalletCurrencyId = walletCurrency.Id;
            return await _transactionRepository.AddAsync(transaction);
        }

        public async Task<Transaction?> GetTransactionByIdAsync(Guid id)
        {
            return await _transactionRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Transaction>> GetWalletTransactionsAsync(Guid walletId)
        {
            return await _transactionRepository.GetWalletTransactionsAsync(walletId);
        }

        public async Task<IEnumerable<Transaction>> GetWalletCurrencyTransactionsAsync(Guid walletId, string currency)
        {
            return await _transactionRepository.GetWalletCurrencyTransactionsAsync(walletId, currency);
        }

        public async Task<decimal> GetWalletBalanceAsync(Guid walletId, string currency)
        {
            var transactions = await GetWalletCurrencyTransactionsAsync(walletId, currency);
            return transactions.Sum(t => t.Amount);
        }
    }
}