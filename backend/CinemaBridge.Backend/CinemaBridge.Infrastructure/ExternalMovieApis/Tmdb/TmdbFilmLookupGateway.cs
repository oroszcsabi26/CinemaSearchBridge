using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using CinemaBridge.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace CinemaBridge.Infrastructure.ExternalMovieApis.Tmdb
{
    public class TmdbFilmLookupGateway : IFilmLookupGateway
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly TmdbGatewayOptions _options;

        public TmdbFilmLookupGateway(IHttpClientFactory httpClientFactory, IOptions<TmdbGatewayOptions> options)
        {
            _httpClientFactory = httpClientFactory;
            _options = options.Value;
        }

        public string SourceKey => "tmdb";

        public async Task<List<FilmMatchItem>> SearchAsync(string title, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_options.ApiKey))
            {
                throw new InvalidOperationException("TMDB API key is missing.");
            }

            var client = _httpClientFactory.CreateClient();

            var searchUrl = $"{_options.BaseUrl}search/movie?api_key={_options.ApiKey}&query={Uri.EscapeDataString(title)}&include_adult=true";

            var searchResponse = await client.GetFromJsonAsync<TmdbSearchEnvelope>(searchUrl, cancellationToken);

            if (searchResponse?.Results == null || searchResponse.Results.Count == 0)
            {
                return new List<FilmMatchItem>();
            }

            var selectedHits = searchResponse.Results
                .Where(x => x.Id > 0)
                .Take(5)
                .ToList();

            var itemTasks = selectedHits.Select(hit =>
                LoadMovieWithCreditsAsync(client, hit, cancellationToken));

            var items = await Task.WhenAll(itemTasks);

            return items
                .Where(x => x != null)
                .Select(x => x!)
                .ToList();
        }

        private async Task<FilmMatchItem?> LoadMovieWithCreditsAsync(HttpClient client, TmdbSearchHit hit, CancellationToken cancellationToken)
        {
            var detailsUrl = $"{_options.BaseUrl}movie/{hit.Id}?api_key={_options.ApiKey}";

            var creditsUrl = $"{_options.BaseUrl}movie/{hit.Id}/credits?api_key={_options.ApiKey}";

            var detailsTask = client.GetFromJsonAsync<TmdbFilmDetails>(detailsUrl, cancellationToken);

            var creditsTask = client.GetFromJsonAsync<TmdbCreditsEnvelope>(creditsUrl, cancellationToken);

            await Task.WhenAll(detailsTask, creditsTask);

            var details = await detailsTask;
            var credits = await creditsTask;

            if (details == null)
            {
                return null;
            }

            return new FilmMatchItem
            {
                Title = details.Title ?? hit.Title ?? string.Empty,
                Year = ExtractYear(details.ReleaseDate ?? hit.ReleaseDate),
                Directors = ExtractDirectors(credits)
            };
        }

        private static string ExtractYear(string? releaseDate)
        {
            if (string.IsNullOrWhiteSpace(releaseDate) || releaseDate.Length < 4)
            {
                return string.Empty;
            }

            return releaseDate[..4];
        }

        private static List<string> ExtractDirectors(TmdbCreditsEnvelope? credits)
        {
            if (credits?.Crew == null)
            {
                return new List<string>();
            }

            return credits.Crew
                .Where(x => string.Equals(x.Job, "Director", StringComparison.OrdinalIgnoreCase))
                .Select(x => x.Name)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!)
                .Distinct()
                .ToList();
        }
    }
}