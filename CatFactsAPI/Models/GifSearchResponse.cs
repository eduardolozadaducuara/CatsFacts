namespace CatFactsAPI.Models
{
    public class GifSearchResponse
    {
        public string Query { get; set; } = string.Empty;

        public string FirstThreeWords { get; set; } = string.Empty;

        public string? GifUrl { get; set; }

        public string SearchTimestamp { get; set; } = string.Empty;

        public bool Success { get; set; }
    }
}
