namespace MultiCurrencyWallets.Configuration
{
    public class NbpApiOptions
    {
        public const string ConfigSection = "ExternalApis:NBP";
        public string BaseUrl { get; set; } = string.Empty;
        public string ExchangeRatesTableBEndpoint { get; set; } = string.Empty;

        public string GetExchangeRatesTableBUrl()
        {
            return $"{BaseUrl.TrimEnd('/')}{ExchangeRatesTableBEndpoint}";
        }
    }
}
