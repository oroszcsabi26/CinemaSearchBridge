using System.Text.Json.Serialization;

namespace CinemaBridge.Application.Models
{
    public class FilmSearchResponse
    {
        [JsonPropertyName("movies")]
        public List<FilmMatchItem> Movies { get; set; } = new();
    }

    public class FilmMatchItem
    {
        [JsonPropertyName("Title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("Year")]
        public string Year { get; set; } = string.Empty;

        [JsonPropertyName("Director")]
        public List<string> Directors { get; set; } = new();
    }
}