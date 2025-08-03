namespace MultiCurrencyWallets.Models
{
    public class ImportLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Source { get; set; } = string.Empty;
        public DateTime ImportDate { get; set; } = DateTime.UtcNow;
        public string RawData { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public int RecordsProcessed { get; set; }
        public int RecordsSucceeded { get; set; }
        public int RecordsFailed { get; set; }
    }
}
