using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using CinemaBridge.Application.SearchPipeline;
using Microsoft.Extensions.Caching.Memory;

namespace CinemaBridge.Tests.ApplicationTests
{
    public class FilmQueryCoordinatorAuditTests
    {
        [Fact]
        public async Task SearchAsync_WhenGatewayReturnsMovies_WritesAuditEntryWithExpectedValues()
        {
            var gateway = new TwoResultFilmGateway("omdb");
            var auditWriter = new RememberingAuditWriter();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());

            var coordinator = new FilmQueryCoordinator(new List<IFilmLookupGateway> { gateway }, auditWriter, memoryCache);

            var response = await coordinator.SearchAsync(
                "  Blade Runner  ",
                "OMDB",
                CancellationToken.None);

            Assert.Equal(2, response.Movies.Count);

            var auditEntry = Assert.Single(auditWriter.Entries);

            Assert.Equal("Blade Runner", auditEntry.RequestedTitle);
            Assert.Equal("omdb", auditEntry.SelectedApi);
            Assert.Equal(2, auditEntry.ResultCount);
            Assert.False(auditEntry.ServedFromCache);
        }

        private class TwoResultFilmGateway : IFilmLookupGateway
        {
            public TwoResultFilmGateway(string sourceKey)
            {
                SourceKey = sourceKey;
            }

            public string SourceKey { get; }

            public Task<List<FilmMatchItem>> SearchAsync(string title, CancellationToken cancellationToken)
            {
                var items = new List<FilmMatchItem>
                {
                    new FilmMatchItem
                    {
                        Title = "Blade Runner",
                        Year = "1982",
                        Directors = new List<string>
                        {
                            "Ridley Scott"
                        }
                    },
                    new FilmMatchItem
                    {
                        Title = "Blade Runner 2049",
                        Year = "2017",
                        Directors = new List<string>
                        {
                            "Denis Villeneuve"
                        }
                    }
                };

                return Task.FromResult(items);
            }
        }

        private class RememberingAuditWriter : ISearchAuditWriter
        {
            public List<RememberedAuditEntry> Entries { get; } = new();

            public Task SaveAsync(string requestedTitle, string selectedApi, int resultCount, bool servedFromCache, CancellationToken cancellationToken)
            {
                Entries.Add(new RememberedAuditEntry
                {
                    RequestedTitle = requestedTitle,
                    SelectedApi = selectedApi,
                    ResultCount = resultCount,
                    ServedFromCache = servedFromCache
                });

                return Task.CompletedTask;
            }
        }

        private class RememberedAuditEntry
        {
            public string RequestedTitle { get; set; } = string.Empty;

            public string SelectedApi { get; set; } = string.Empty;

            public int ResultCount { get; set; }

            public bool ServedFromCache { get; set; }
        }
    }
}