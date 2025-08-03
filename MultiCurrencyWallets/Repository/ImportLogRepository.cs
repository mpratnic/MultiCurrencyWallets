using Microsoft.EntityFrameworkCore;
using MultiCurrencyWallets.Data;
using MultiCurrencyWallets.Models;
using MultiCurrencyWallets.Repository.Interfaces;

namespace MultiCurrencyWallets.Repository
{
    public class ImportLogRepository : GenericRepository<ImportLog>, IImportLogRepository
    {
        public ImportLogRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ImportLog>> GetLatestLogsAsync(int count)
        {
            return await base._context.Set<ImportLog>()
                .OrderByDescending(l => l.ImportDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<ImportLog>> GetLogsByDateRangeAsync(DateTime start, DateTime end)
        {
            return await base._context.Set<ImportLog>()
                .Where(l => l.ImportDate >= start && l.ImportDate <= end)
                .OrderByDescending(l => l.ImportDate)
                .ToListAsync();
        }

        public async Task<ImportLog?> GetLastSuccessfulImportAsync(string source)
        {
            return await base._context.Set<ImportLog>()
                .Where(l => l.Source == source && l.IsSuccess)
                .OrderByDescending(l => l.ImportDate)
                .FirstOrDefaultAsync();
        }
    }
}
