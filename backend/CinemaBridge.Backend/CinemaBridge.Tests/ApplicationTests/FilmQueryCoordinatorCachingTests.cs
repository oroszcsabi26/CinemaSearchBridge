using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using CinemaBridge.Application.SearchPipeline;
using Microsoft.Extensions.Caching.Memory;

namespace CinemaBridge.Tests.ApplicationTests
{
    public class FilmQueryCoordinatorCachingTests
    {
        [Fact]
        public async Task SearchAsync_WhenSameRequestIsRepeated_UsesCachedResultOnSecondCall()
        {
            var gateway = new CountingFilmGateway("tmdb");
            var auditWriter = new CapturingAuditWriter();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());

            var coordinator = new FilmQueryCoordinator(
                new List<IFilmLookupGateway> { gateway },
                auditWriter,
                memoryCache);

            var firstResponse = await coordinator.SearchAsync(
                "Silent Meridian",
                "tmdb",
                CancellationToken.None);

            var secondResponse = await coordinator.SearchAsync(
                "Silent Meridian",
                "tmdb",
                CancellationToken.None);

            Assert.Single(firstResponse.Movies);
            Assert.Single(secondResponse.Movies);

            Assert.Equal(1, gateway.CallCount);

            Assert.Equal(2, auditWriter.CapturedEntries.Count);
            Assert.False(auditWriter.CapturedEntries[0].ServedFromCache);
            Assert.True(auditWriter.CapturedEntries[1].ServedFromCache);
        }

        private class CountingFilmGateway : IFilmLookupGateway
        {
            public CountingFilmGateway(string sourceKey)
            {
                SourceKey = sourceKey;
            }

            public string SourceKey { get; }

            public int CallCount { get; private set; }

            public Task<List<FilmMatchItem>> SearchAsync(string title, CancellationToken cancellationToken)
            {
                CallCount++;

                var result = new List<FilmMatchItem>
                {
                    new FilmMatchItem
                    {
                        Title = "Silent Meridian",
                        Year = "2020",
                        Directors = new List<string>
                        {
                            "Elena Kovács",
                            "Jonas Rhee"
                        }
                    }
                };

                return Task.FromResult(result);
            }
        }

        private class CapturingAuditWriter : ISearchAuditWriter
        {
            public List<CapturedAuditEntry> CapturedEntries { get; } = new();

            public Task SaveAsync(string requestedTitle, string selectedApi, int resultCount, bool servedFromCache, CancellationToken cancellationToken)
            {
                CapturedEntries.Add(new CapturedAuditEntry
                {
                    RequestedTitle = requestedTitle,
                    SelectedApi = selectedApi,
                    ResultCount = resultCount,
                    ServedFromCache = servedFromCache
                });

                return Task.CompletedTask;
            }
        }

        private class CapturedAuditEntry
        {
            public string RequestedTitle { get; set; } = string.Empty;

            public string SelectedApi { get; set; } = string.Empty;

            public int ResultCount { get; set; }

            public bool ServedFromCache { get; set; }
        }
    }
}