using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Services
{
    public class CurrencyRateService : ICurrencyRateService
    {
        private readonly ICurrencyRateRepository _currencyRateRepository;
        private readonly IBrokerService _brokerService;

        public CurrencyRateService(ICurrencyRateRepository currencyRateRepository,
                                   IBrokerService brokerService)
        {
            _currencyRateRepository = currencyRateRepository;
            _brokerService = brokerService;
        }

        public async Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency)
        {
            if (fromCurrency == toCurrency) 
                return await Task.FromResult(1m);

            var directRate = await _currencyRateRepository.GetRateAsync(fromCurrency, toCurrency);
            if (directRate != null)
                return directRate.Rate;

            var inverseRate = await _currencyRateRepository.GetRateAsync(toCurrency, fromCurrency);
            if (inverseRate != null)
                return (1 / inverseRate.Rate);

            var broker = await _brokerService.GetDefaultBrokerAsync();

            if (broker == null)
                throw new InvalidOperationException("No broker configuration found");

            if (fromCurrency != broker.BaseCurrency && toCurrency != broker.BaseCurrency)
            {
                var fromBaseRate = await GetExchangeRateAsync(fromCurrency, broker.BaseCurrency);
                var toBaseRate = await GetExchangeRateAsync(broker.BaseCurrency, toCurrency);
                return fromBaseRate * toBaseRate;
            }

            throw new InvalidOperationException($"No exchange rate found for {fromCurrency} to {toCurrency}");
        }

        public async Task<decimal> ConvertAmountAsync(decimal amount, string fromCurrency, string toCurrency)
        {
            var rate = await GetExchangeRateAsync(fromCurrency, toCurrency);
            return Math.Round(amount * rate, 2);
        }

        public async Task UpdateRateAsync(string fromCurrency, string toCurrency, decimal rate, DateTime effectiveDate)
        {
            if (rate <= 0)
                throw new ArgumentException("Rate must be positive", nameof(rate));

            var existingRate = await _currencyRateRepository.GetRateAsync(fromCurrency, toCurrency);
            if (existingRate != null)
            {
                existingRate.Rate = rate;
                existingRate.EffectiveDate = effectiveDate;
                await _currencyRateRepository.UpdateAsync(existingRate);
            }
            else
            {
                var newRate = new CurrencyRate
                {
                    BaseCurrency = fromCurrency,
                    TargetCurrency = toCurrency,
                    Rate = rate,
                    EffectiveDate = effectiveDate
                };

                await _currencyRateRepository.AddAsync(newRate);
            }
        }

        public async Task<IEnumerable<CurrencyRate>> GetAllRatesAsync()
        {
            return await _currencyRateRepository.GetAllAsync();
        }
    }
}
