using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Repository.Interfaces
{
    public interface ICurrencyRateRepository : IGenericRepository<CurrencyRate>
    {
        Task<CurrencyRate?> GetRateAsync(string baseCurrency, string targetCurrency);
        Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency);
        Task<CurrencyRate> UpdateRateAsync(string fromCurrency, string toCurrency, decimal rate, DateTime effectiveDate);
    }
}
