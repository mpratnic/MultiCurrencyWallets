namespace MultiCurrencyWallets.Models
{
    public class WalletCurrency
    { 
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid WalletId { get; set; }
        public decimal Balance { get; set; }
        public string Currency { get; set; }
    }
}
