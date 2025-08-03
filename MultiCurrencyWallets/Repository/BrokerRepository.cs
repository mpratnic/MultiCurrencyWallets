using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;

namespace MultiCurrencyWallets.Repository
{
    public class BrokerRepository : GenericRepository<Broker>, IBrokerRepository
    {
        public BrokerRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Broker?> GetByNameAsync(string name)
        {
            return await base._context.Set<Broker>()
                .FirstOrDefaultAsync(b => b.Name == name);
        }

        public async Task<IEnumerable<Broker>> GetByBaseCurrencyAsync(string baseCurrency)
        {
            return await base._context.Set<Broker>()
                .Where(b => b.BaseCurrency == baseCurrency)
                .ToListAsync();
        }
    }
}
