using CinemaBridge.Application.Abstractions;
using CinemaBridge.Domain.Entities;
using CinemaBridge.Infrastructure.Persistence;

namespace CinemaBridge.Infrastructure.SearchAudit
{
    public class EfSearchAuditWriter : ISearchAuditWriter
    {
        private readonly CinemaBridgeDbContext _dbContext;

        public EfSearchAuditWriter(CinemaBridgeDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task SaveAsync(string requestedTitle, string selectedApi, int resultCount, bool servedFromCache, CancellationToken cancellationToken)
        {
            var entry = new SearchAuditEntry
            {
                RequestedTitle = requestedTitle,
                SelectedApi = selectedApi,
                RequestedAtUtc = DateTime.UtcNow,
                ResultCount = resultCount,
                ServedFromCache = servedFromCache
            };

            _dbContext.SearchAuditEntries.Add(entry);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}