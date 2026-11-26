
using Microsoft.EntityFrameworkCore;
using SharedWorkspace.Api.Models;

namespace SharedWorkspace.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Document> Documents { get; set; }

        public DbSet<DocumentUpdate> DocumentUpdates { get; set; }

        public DbSet<DocumentSnapshot> DocumentSnapshots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Document -> DocumentUpdates (One-to-Many)
            modelBuilder.Entity<Document>()
                .HasMany(d => d.DocumentUpdates)
                .WithOne(u => u.Document)
                .HasForeignKey(u => u.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Document -> DocumentSnapshots (One-to-Many)
            modelBuilder.Entity<Document>()
                .HasMany(d => d.DocumentSnapshots)
                .WithOne(s => s.Document)
                .HasForeignKey(s => s.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for faster document-related queries
            modelBuilder.Entity<DocumentUpdate>()
                .HasIndex(u => u.DocumentId);

            modelBuilder.Entity<DocumentSnapshot>()
                .HasIndex(s => s.DocumentId);
        }
    }
}
