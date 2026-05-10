using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CinemaBridge.Application.SearchPipeline
{
    public class FilmQueryCoordinator : IFilmQueryCoordinator
    {
        private readonly IEnumerable<IFilmLookupGateway> _gateways;
        private readonly ISearchAuditWriter _auditWriter;
        private readonly IMemoryCache _cache;

        public FilmQueryCoordinator(IEnumerable<IFilmLookupGateway> gateways, ISearchAuditWriter auditWriter, IMemoryCache cache)
        {
            _gateways = gateways;
            _auditWriter = auditWriter;
            _cache = cache;
        }

        public async Task<FilmSearchResponse> SearchAsync(string requestedTitle, string selectedApi, CancellationToken cancellationToken)
        {
            var normalizedTitle = requestedTitle.Trim();
            var normalizedApi = selectedApi.Trim().ToLowerInvariant();

            var gateway = _gateways.FirstOrDefault(x =>
                string.Equals(x.SourceKey, normalizedApi, StringComparison.OrdinalIgnoreCase));

            if (gateway == null)
            {
                throw new ArgumentException($"Unsupported movie API: {selectedApi}");
            }

            var cacheKey = BuildCacheKey(normalizedApi, normalizedTitle);

            if (_cache.TryGetValue(cacheKey, out FilmSearchResponse? cachedResponse) && cachedResponse != null)
            {
                await _auditWriter.SaveAsync(
                    normalizedTitle,
                    normalizedApi,
                    cachedResponse.Movies.Count,
                    servedFromCache: true,
                    cancellationToken);

                    return cachedResponse;
            }

            var movies = await gateway.SearchAsync(normalizedTitle, cancellationToken);

            var response = new FilmSearchResponse
            {
                Movies = movies
            };

            _cache.Set(
                cacheKey,
                response,
                new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
                    SlidingExpiration = TimeSpan.FromMinutes(10)
                });

            await _auditWriter.SaveAsync(
                normalizedTitle,
                normalizedApi,
                response.Movies.Count,
                servedFromCache: false,
                cancellationToken);

            return response;
        }

        private static string BuildCacheKey(string api, string title)
        {
            return $"film-search::{api}::{title.ToLowerInvariant()}";
        }
    }
}