using System.Text.Json.Serialization;

namespace CinemaBridge.Infrastructure.ExternalMovieApis.Tmdb
{
    public class TmdbSearchEnvelope
    {
        [JsonPropertyName("results")]
        public List<TmdbSearchHit>? Results { get; set; }
    }

    public class TmdbSearchHit
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("release_date")]
        public string? ReleaseDate { get; set; }
    }

    public class TmdbFilmDetails
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("release_date")]
        public string? ReleaseDate { get; set; }
    }

    public class TmdbCreditsEnvelope
    {
        [JsonPropertyName("crew")]
        public List<TmdbCrewMember>? Crew { get; set; }
    }

    public class TmdbCrewMember
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("job")]
        public string? Job { get; set; }
    }
}