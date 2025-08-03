using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;

namespace MultiCurrencyWallets.Repository
{
    public class CurrencyRateRepository : GenericRepository<CurrencyRate>, ICurrencyRateRepository
    {
        public CurrencyRateRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<CurrencyRate?> GetRateAsync(string baseCurrency, string targetCurrency)
        {
            return await _dbSet
                .FirstOrDefaultAsync(r => r.BaseCurrency == baseCurrency && r.TargetCurrency == targetCurrency);
        }

        public async Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency)
        {
            if (fromCurrency == toCurrency)
                return 1m;

            var directRate = await GetRateAsync(fromCurrency, toCurrency);
            if (directRate != null)
                return directRate.Rate;

            var inverseRate = await GetRateAsync(toCurrency, fromCurrency);
            if (inverseRate != null)
                return 1 / inverseRate.Rate;

            // Try to find a rate through the base currency
            var broker = await _context.Brokers.FirstOrDefaultAsync();
            if (broker == null)
                throw new InvalidOperationException("No broker configuration found");

            var baseCurrency = broker.BaseCurrency;
            
            if (fromCurrency != baseCurrency && toCurrency != baseCurrency)
            {
                var fromBaseRate = await GetExchangeRateAsync(fromCurrency, baseCurrency);
                var toBaseRate = await GetExchangeRateAsync(baseCurrency, toCurrency);
                return fromBaseRate * toBaseRate;
            }

            throw new InvalidOperationException($"No exchange rate found for {fromCurrency} to {toCurrency}");
        }

        public async Task<CurrencyRate> UpdateRateAsync(string fromCurrency, string toCurrency, decimal rate, DateTime effectiveDate)
        {
            var existingRate = await GetRateAsync(fromCurrency, toCurrency);
            if (existingRate != null)
            {
                existingRate.Rate = rate;
                existingRate.EffectiveDate = effectiveDate;
                await SaveChangesAsync();
                return existingRate;
            }

            var newRate = new CurrencyRate
            {
                BaseCurrency = fromCurrency,
                TargetCurrency = toCurrency,
                Rate = rate,
                EffectiveDate = effectiveDate
            };

            return await AddAsync(newRate);
        }
    }
}
