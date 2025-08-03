using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Repository.Interfaces
{
    public interface IBrokerRepository : IGenericRepository<Broker>
    {
        Task<Broker?> GetByNameAsync(string name);
        Task<IEnumerable<Broker>> GetByBaseCurrencyAsync(string baseCurrency);
    }
}
