using MultiCurrencyWallets.Models;

namespace MultiCurrencyWallets.Repository.Interfaces
{
    public interface IImportLogRepository : IGenericRepository<ImportLog>
    {
        Task<IEnumerable<ImportLog>> GetLatestLogsAsync(int count);
        Task<IEnumerable<ImportLog>> GetLogsByDateRangeAsync(DateTime start, DateTime end);
        Task<ImportLog?> GetLastSuccessfulImportAsync(string source);
    }
}
