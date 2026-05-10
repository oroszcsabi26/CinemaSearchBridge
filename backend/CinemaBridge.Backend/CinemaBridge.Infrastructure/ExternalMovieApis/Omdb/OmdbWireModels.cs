using System.Text.Json.Serialization;

namespace CinemaBridge.Infrastructure.ExternalMovieApis.Omdb
{
    public class OmdbSearchEnvelope
    {
        [JsonPropertyName("Search")]
        public List<OmdbSearchHit>? SearchResults { get; set; }

        [JsonPropertyName("Response")]
        public string? Response { get; set; }

        [JsonPropertyName("Error")]
        public string? Error { get; set; }
    }

    public class OmdbSearchHit
    {
        [JsonPropertyName("Title")]
        public string? Title { get; set; }

        [JsonPropertyName("Year")]
        public string? Year { get; set; }

        [JsonPropertyName("imdbID")]
        public string? ImdbId { get; set; }
    }

    public class OmdbFilmDetails
    {
        [JsonPropertyName("Title")]
        public string? Title { get; set; }

        [JsonPropertyName("Year")]
        public string? Year { get; set; }

        [JsonPropertyName("Director")]
        public string? Director { get; set; }

        [JsonPropertyName("Response")]
        public string? Response { get; set; }

        [JsonPropertyName("Error")]
        public string? Error { get; set; }
    }
}