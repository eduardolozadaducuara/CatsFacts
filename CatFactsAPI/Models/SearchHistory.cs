using System.ComponentModel.DataAnnotations;

namespace CatFactsAPI.Models
{
    public class SearchHistory
    {
        public int Id { get; set; }

        [Required]
        public DateTime SearchDate { get; set; }

        [Required]
        [StringLength(1000)]
        public string CompleteFact { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string SearchQuery { get; set; } = string.Empty;

        [StringLength(500)]
        public string? GifUrl { get; set; }
    }
} 