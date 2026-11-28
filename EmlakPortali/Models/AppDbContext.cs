using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Listing> Listings { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Listing>().Property(p => p.Price).HasPrecision(18, 2);

            // mesaj silinmeden ilan silinebilsin
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Listing)
                .WithMany()
                .HasForeignKey(m => m.ListingId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Seed();
        }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
