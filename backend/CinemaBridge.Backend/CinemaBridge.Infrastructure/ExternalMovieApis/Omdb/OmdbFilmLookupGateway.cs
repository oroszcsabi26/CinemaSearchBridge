using CinemaBridge.Application.Abstractions;
using CinemaBridge.Application.Models;
using CinemaBridge.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace CinemaBridge.Infrastructure.ExternalMovieApis.Omdb
{
    public class OmdbFilmLookupGateway : IFilmLookupGateway
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly OmdbGatewayOptions _options;

        public OmdbFilmLookupGateway(IHttpClientFactory httpClientFactory, IOptions<OmdbGatewayOptions> options)
        {
            _httpClientFactory = httpClientFactory;
            _options = options.Value;
        }

        public string SourceKey => "omdb";

        public async Task<List<FilmMatchItem>> SearchAsync(string title, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_options.ApiKey))
            {
                throw new InvalidOperationException("OMDb API key is missing.");
            }

            var client = _httpClientFactory.CreateClient();

            var searchUrl = $"{_options.BaseUrl}?s={Uri.EscapeDataString(title)}&type=movie&apikey={_options.ApiKey}";

            var searchResponse = await client.GetFromJsonAsync<OmdbSearchEnvelope>(
                searchUrl,
                cancellationToken);

            if (searchResponse?.SearchResults == null || searchResponse.Response == "False")
            {
                return new List<FilmMatchItem>();
            }

            var selectedHits = searchResponse.SearchResults
                .Where(x => !string.IsNullOrWhiteSpace(x.ImdbId))
                .Take(5)
                .ToList();

            var detailTasks = selectedHits.Select(hit =>
                LoadDetailsAsync(client, hit, cancellationToken));

            var details = await Task.WhenAll(detailTasks);

            return details
                .Where(x => x != null)
                .Select(x => x!)
                .ToList();
        }

        private async Task<FilmMatchItem?> LoadDetailsAsync(HttpClient client, OmdbSearchHit hit, CancellationToken cancellationToken)
        {
            var detailsUrl = $"{_options.BaseUrl}?i={Uri.EscapeDataString(hit.ImdbId!)}&apikey={_options.ApiKey}";

            var details = await client.GetFromJsonAsync<OmdbFilmDetails>(detailsUrl, cancellationToken);

            if (details == null || details.Response == "False")
            {
                return null;
            }

            return new FilmMatchItem
            {
                Title = details.Title ?? hit.Title ?? string.Empty,
                Year = details.Year ?? hit.Year ?? string.Empty,
                Directors = SplitDirectors(details.Director)
            };
        }

        private static List<string> SplitDirectors(string? directorText)
        {
            if (string.IsNullOrWhiteSpace(directorText) || directorText == "N/A")
            {
                return new List<string>();
            }

            return directorText
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
        }
    }
}