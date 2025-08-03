namespace MultiCurrencyWallets.Models
{
    public class CurrencyRate
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string BaseCurrency { get; set; }
        public string TargetCurrency { get; set; }
        public decimal Rate { get; set; }
        public DateTime EffectiveDate { get; set; } = DateTime.UtcNow;
    }
}
