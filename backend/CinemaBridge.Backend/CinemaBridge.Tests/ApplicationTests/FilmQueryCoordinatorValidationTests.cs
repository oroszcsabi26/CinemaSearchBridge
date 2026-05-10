using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using CinemaBridge.Application.SearchPipeline;
using Microsoft.Extensions.Caching.Memory;

namespace CinemaBridge.Tests.ApplicationTests
{
    public class FilmQueryCoordinatorValidationTests
    {
        [Fact]
        public async Task SearchAsync_WhenApiNameIsUnsupported_ThrowsArgumentException()
        {
            var gateway = new StubFilmGateway("omdb");
            var auditWriter = new SilentAuditWriter();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());

            var coordinator = new FilmQueryCoordinator(
                new List<IFilmLookupGateway> { gateway },
                auditWriter,
                memoryCache);

            var exception = await Assert.ThrowsAsync<ArgumentException>(() =>
                coordinator.SearchAsync(
                    "Avatar",
                    "unknown-api",
                    CancellationToken.None));

            Assert.Contains("Unsupported movie API", exception.Message);
        }

        private class StubFilmGateway : IFilmLookupGateway
        {
            public StubFilmGateway(string sourceKey)
            {
                SourceKey = sourceKey;
            }

            public string SourceKey { get; }

            public Task<List<FilmMatchItem>> SearchAsync(string title, CancellationToken cancellationToken)
            {
                return Task.FromResult(new List<FilmMatchItem>());
            }
        }

        private class SilentAuditWriter : ISearchAuditWriter
        {
            public Task SaveAsync(string requestedTitle, string selectedApi, int resultCount, bool servedFromCache, CancellationToken cancellationToken)
            {
                return Task.CompletedTask;
            }
        }

        [Fact]
        public async Task SearchAsync_WhenApiNameHasDifferentCasingAndSpaces_StillFindsGateway()
        {
            var gateway = new StubFilmGateway("tmdb");
            var auditWriter = new SilentAuditWriter();

            using var memoryCache = new MemoryCache(new MemoryCacheOptions());

            var coordinator = new FilmQueryCoordinator(
                new List<IFilmLookupGateway> { gateway },
                auditWriter,
                memoryCache);

            var response = await coordinator.SearchAsync(
                "Avatar",
                "  TMDB  ",
                CancellationToken.None);

            Assert.NotNull(response);
            Assert.Empty(response.Movies);
        }
    }
}