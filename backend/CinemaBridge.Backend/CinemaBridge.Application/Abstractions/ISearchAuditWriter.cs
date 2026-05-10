namespace CinemaBridge.Application.Abstractions
{
    public interface ISearchAuditWriter
    {
        Task SaveAsync(string requestedTitle, string selectedApi, int resultCount, bool servedFromCache, CancellationToken cancellationToken);
    }
}