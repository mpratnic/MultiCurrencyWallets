using Microsoft.Extensions.Options;
using MultiCurrencyWallets.Configuration;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Services
{
    public class BrokerService : IBrokerService
    {
        private readonly IBrokerRepository _brokerRepository;
        private readonly BrokerOptions _brokerOptions;

        public BrokerService(
            IBrokerRepository brokerRepository,
            IOptions<BrokerOptions> brokerOptions)
        {
            _brokerRepository = brokerRepository;
            _brokerOptions = brokerOptions.Value;
        }

        public async Task<Broker> CreateBrokerAsync(Broker broker)
        {
            // Check if broker with same name already exists
            var existingBroker = await _brokerRepository.GetByNameAsync(broker.Name);
            if (existingBroker != null)
                throw new InvalidOperationException($"Broker with name '{broker.Name}' already exists");

            return await _brokerRepository.AddAsync(broker);
        }

        public async Task<Broker?> GetBrokerByIdAsync(Guid id)
        {
            return await _brokerRepository.GetByIdAsync(id);
        }

        public async Task<Broker?> GetBrokerByNameAsync(string name)
        {
            return await _brokerRepository.GetByNameAsync(name);
        }

        public async Task<IEnumerable<Broker>> GetAllBrokersAsync()
        {
            return await _brokerRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Broker>> GetBrokersByBaseCurrencyAsync(string baseCurrency)
        {
            return await _brokerRepository.GetByBaseCurrencyAsync(baseCurrency);
        }

        public async Task<Broker> UpdateBrokerAsync(Broker broker)
        {
            var existingBroker = await _brokerRepository.GetByIdAsync(broker.Id);
            if (existingBroker == null)
                throw new KeyNotFoundException($"Broker with ID {broker.Id} not found");

            // Check if name is being changed and if new name is already taken
            if (!existingBroker.Name.Equals(broker.Name, StringComparison.OrdinalIgnoreCase))
            {
                var brokerWithSameName = await _brokerRepository.GetByNameAsync(broker.Name);
                if (brokerWithSameName != null && brokerWithSameName.Id != broker.Id)
                    throw new InvalidOperationException($"Broker with name '{broker.Name}' already exists");
            }

            existingBroker.Name = broker.Name;
            existingBroker.Description = broker.Description;
            existingBroker.BaseCurrency = broker.BaseCurrency;
            existingBroker.TodayDate = broker.TodayDate;

            return await _brokerRepository.UpdateAsync(existingBroker);
        }

        public async Task<Broker?> GetDefaultBrokerAsync()
        {
            if (string.IsNullOrEmpty(_brokerOptions.DefaultBrokerName))
                throw new InvalidOperationException("Default broker name is not configured");

            return await GetBrokerByNameAsync(_brokerOptions.DefaultBrokerName);
        }

        public async Task<bool> DeleteBrokerAsync(Guid id)
        {
            if (!await _brokerRepository.ExistsAsync(id))
                return false;

            return await _brokerRepository.DeleteAsync(id);
        }
    }
}
