using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using CinemaBridge.Application.SearchPipeline;
using Microsoft.Extensions.Caching.Memory;

namespace CinemaBridge.Tests.ApplicationTests
{
    public class FilmQueryCoordinatorEmptyResultTests
    {
        [Fact]
        public async Task SearchAsync_WhenGatewayReturnsNoMovies_ReturnsEmptyMoviesListAndWritesAudit()
        {
            var gateway = new EmptyFilmGateway("omdb");
            var auditWriter = new TrackingAuditWriter();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());

            var coordinator = new FilmQueryCoordinator(
                new List<IFilmLookupGateway> { gateway },
                auditWriter,
                memoryCache);

            var response = await coordinator.SearchAsync(
                "DefinitelyNotExistingFilmTitle",
                "omdb",
                CancellationToken.None);

            Assert.NotNull(response);
            Assert.Empty(response.Movies);

            var auditEntry = Assert.Single(auditWriter.Entries);
            Assert.Equal("DefinitelyNotExistingFilmTitle", auditEntry.RequestedTitle);
            Assert.Equal("omdb", auditEntry.SelectedApi);
            Assert.Equal(0, auditEntry.ResultCount);
            Assert.False(auditEntry.ServedFromCache);
        }

        private class EmptyFilmGateway : IFilmLookupGateway
        {
            public EmptyFilmGateway(string sourceKey)
            {
                SourceKey = sourceKey;
            }

            public string SourceKey { get; }

            public Task<List<FilmMatchItem>> SearchAsync(string title, CancellationToken cancellationToken)
            {
                return Task.FromResult(new List<FilmMatchItem>());
            }
        }

        private class TrackingAuditWriter : ISearchAuditWriter
        {
            public List<TrackedAuditEntry> Entries { get; } = new();

            public Task SaveAsync(string requestedTitle, string selectedApi, int resultCount, bool servedFromCache, CancellationToken cancellationToken)
            {
                Entries.Add(new TrackedAuditEntry
                {
                    RequestedTitle = requestedTitle,
                    SelectedApi = selectedApi,
                    ResultCount = resultCount,
                    ServedFromCache = servedFromCache
                });

                return Task.CompletedTask;
            }
        }

        private class TrackedAuditEntry
        {
            public string RequestedTitle { get; set; } = string.Empty;

            public string SelectedApi { get; set; } = string.Empty;

            public int ResultCount { get; set; }

            public bool ServedFromCache { get; set; }
        }
    }
}