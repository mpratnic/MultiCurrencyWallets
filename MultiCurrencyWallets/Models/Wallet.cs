namespace MultiCurrencyWallets.Models
{
    public class Wallet
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid BrokerId { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
