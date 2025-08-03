using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Services.Interfaces
{
    public interface INbpImportService
    {
        Task<ImportLog> ImportCurrentRatesAsync();
        Task<IEnumerable<ImportLog>> GetImportHistoryAsync(int count = 10);
        Task<ImportLog?> GetLastSuccessfulImportAsync();
    }
}
