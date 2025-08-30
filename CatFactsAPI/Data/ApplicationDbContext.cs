using CatFactsAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CatFactsAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<SearchHistory> SearchHistory { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SearchHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.SearchDate).IsRequired();
                entity.Property(e => e.CompleteFact).IsRequired();
                entity.Property(e => e.SearchQuery).HasMaxLength(100).IsRequired();
                entity.Property(e => e.GifUrl).HasMaxLength(500);
            });
        }
    }
} 