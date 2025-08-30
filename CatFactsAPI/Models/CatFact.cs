using System.Text.Json.Serialization;

namespace CatFactsAPI.Models
{
    public class CatFact
    {
        [JsonPropertyName("fact")]
        public string Fact { get; set; } = string.Empty;

        [JsonPropertyName("length")]
        public int Length { get; set; }
    }

    public class CatFactResponse
    {
        [JsonPropertyName("fact")]
        public string Fact { get; set; } = string.Empty;

        [JsonPropertyName("length")]
        public int Length { get; set; }
    }
} 