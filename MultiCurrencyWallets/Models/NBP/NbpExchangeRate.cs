using System.Text.Json.Serialization;

namespace MultiCurrencyWallets.Models.NBP
{
    public class NbpExchangeRate
    {
        [JsonPropertyName("effectiveDate")]
        public string EffectiveDate { get; set; } = string.Empty;

        [JsonPropertyName("no")]
        public string TableNumber { get; set; } = string.Empty;

        [JsonPropertyName("rates")]
        public List<NbpRate> Rates { get; set; } = new();
    }

    public class NbpRate
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = string.Empty;

        [JsonPropertyName("mid")]
        public decimal Rate { get; set; }
    }
}
