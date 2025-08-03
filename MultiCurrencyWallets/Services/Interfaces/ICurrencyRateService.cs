using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Services.Interfaces
{
    public interface ICurrencyRateService
    {
        Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency);
        Task<decimal> ConvertAmountAsync(decimal amount, string fromCurrency, string toCurrency);
        Task UpdateRateAsync(string fromCurrency, string toCurrency, decimal rate, DateTime effectiveDate);
        Task<IEnumerable<CurrencyRate>> GetAllRatesAsync();
    }
}
