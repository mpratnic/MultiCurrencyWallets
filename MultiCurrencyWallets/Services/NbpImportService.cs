using System.Text.Json;
using Microsoft.Extensions.Options;
using MultiCurrencyWallets.Configuration;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Models.NBP;
using MultiCurrencyWallets.Repository.Interfaces;
using MultiCurrencyWallets.Services.Interfaces;

namespace MultiCurrencyWallets.Services
{
    public class NbpImportService : INbpImportService
    {
        private readonly IImportLogRepository _importLogRepository;
        private readonly IBrokerService _brokerService;
        private readonly ICurrencyRateService _currencyRateService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly NbpApiOptions _nbpApiOptions;
        private const string SOURCE_NAME = "NBP_API";

        public NbpImportService(
            IImportLogRepository importLogRepository,
            IBrokerService brokerService,
            ICurrencyRateService currencyRateService,
            IHttpClientFactory httpClientFactory,
            IOptions<NbpApiOptions> nbpApiOptions)
        {
            _importLogRepository = importLogRepository;
            _brokerService = brokerService;
            _currencyRateService = currencyRateService;
            _httpClientFactory = httpClientFactory;
            _nbpApiOptions = nbpApiOptions.Value;
        }

        public async Task<ImportLog> ImportCurrentRatesAsync()
        {
            var importLog = new ImportLog
            {
                Source = SOURCE_NAME,
                ImportDate = DateTime.UtcNow
            };

            try
            {
                var broker = await _brokerService.GetDefaultBrokerAsync();
                if (broker == null)
                    throw new InvalidOperationException("No broker configuration found");

                var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                var response = await httpClient.GetAsync(_nbpApiOptions.GetExchangeRatesTableBUrl());
                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                importLog.RawData = jsonContent;

                var nbpRates = JsonSerializer.Deserialize<List<NbpExchangeRate>>(jsonContent);
                if (nbpRates == null || !nbpRates.Any())
                    throw new InvalidOperationException("No data received from NBP API");

                var currentRates = nbpRates.First();
                var effectiveDate = DateTime.Parse(currentRates.EffectiveDate);

                // Process each rate
                foreach (var rate in currentRates.Rates)
                {
                    try
                    {
                        var currencyRate = new CurrencyRate
                        {
                            BaseCurrency = broker.BaseCurrency,
                            TargetCurrency = rate.Code,
                            Rate = rate.Rate
                        };

                        await _currencyRateService.UpdateRateAsync(currencyRate.BaseCurrency, currencyRate.TargetCurrency, currencyRate.Rate, effectiveDate);
                        importLog.RecordsSucceeded++;
                    }
                    catch (Exception)
                    {
                        importLog.RecordsFailed++;
                    }
                    finally
                    {
                        importLog.RecordsProcessed++;
                    }
                }
                
                importLog.IsSuccess = true;
            }
            catch (Exception ex)
            {
                importLog.IsSuccess = false;
                importLog.ErrorMessage = ex.Message;
            }

            await _importLogRepository.AddAsync(importLog);
            await _importLogRepository.SaveChangesAsync();

            return importLog;
        }

        public async Task<IEnumerable<ImportLog>> GetImportHistoryAsync(int count = 10)
        {
            return await _importLogRepository.GetLatestLogsAsync(count);
        }

        public async Task<ImportLog?> GetLastSuccessfulImportAsync()
        {
            return await _importLogRepository.GetLastSuccessfulImportAsync(SOURCE_NAME);
        }
    }
}
