namespace MultiCurrencyWallets.Models
{
    public class Broker
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime TodayDate { get; set; } = DateTime.UtcNow;
        public string BaseCurrency { get; set; } = "PLN";
    }
}
