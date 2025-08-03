using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Services.Interfaces
{
    public interface IBrokerService
    {
        Task<Broker> CreateBrokerAsync(Broker broker);
        Task<Broker?> GetBrokerByIdAsync(Guid id);
        Task<Broker?> GetBrokerByNameAsync(string name);
        Task<Broker?> GetDefaultBrokerAsync();
        Task<IEnumerable<Broker>> GetAllBrokersAsync();
        Task<IEnumerable<Broker>> GetBrokersByBaseCurrencyAsync(string baseCurrency);
        Task<Broker> UpdateBrokerAsync(Broker broker);
        Task<bool> DeleteBrokerAsync(Guid id);
    }
}
