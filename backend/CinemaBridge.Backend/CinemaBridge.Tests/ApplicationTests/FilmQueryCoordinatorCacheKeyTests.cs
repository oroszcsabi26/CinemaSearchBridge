using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using CinemaBridge.Application.SearchPipeline;
using Microsoft.Extensions.Caching.Memory;

namespace CinemaBridge.Tests.ApplicationTests
{
    public class FilmQueryCoordinatorCacheKeyTests
    {
        [Fact]
        public async Task SearchAsync_WhenSameTitleUsesDifferentApis_DoesNotReuseOtherApiCache()
        {
            var omdbGateway = new NamedGateway("omdb", "OMDb Harbor Variant");
            var tmdbGateway = new NamedGateway("tmdb", "TMDB Harbor Variant");

            var auditWriter = new SilentAuditWriter();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());

            var coordinator = new FilmQueryCoordinator(
                new List<IFilmLookupGateway>
                {
                    omdbGateway,
                    tmdbGateway
                },
                auditWriter,
                memoryCache);

            var omdbResponse = await coordinator.SearchAsync(
                "Harbor of Glass",
                "omdb",
                CancellationToken.None);

            var tmdbResponse = await coordinator.SearchAsync(
                "Harbor of Glass",
                "tmdb",
                CancellationToken.None);

            Assert.Equal("OMDb Harbor Variant", omdbResponse.Movies[0].Title);
            Assert.Equal("TMDB Harbor Variant", tmdbResponse.Movies[0].Title);
            Assert.Equal(1, omdbGateway.CallCount);
            Assert.Equal(1, tmdbGateway.CallCount);
        }

        private class NamedGateway : IFilmLookupGateway
        {
            private readonly string _returnedTitle;

            public NamedGateway(string sourceKey, string returnedTitle)
            {
                SourceKey = sourceKey;
                _returnedTitle = returnedTitle;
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
                        Title = _returnedTitle,
                        Year = "2011",
                        Directors = new List<string>
                        {
                            "Mara Veldt"
                        }
                    }
                };

                return Task.FromResult(result);
            }
        }

        private class SilentAuditWriter : ISearchAuditWriter
        {
            public Task SaveAsync(string requestedTitle, string selectedApi, int resultCount, bool servedFromCache, CancellationToken cancellationToken)
            {
                return Task.CompletedTask;
            }
        }
    }
}