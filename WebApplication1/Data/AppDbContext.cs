using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PropAi.Models;

namespace WebApplication1.Data
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Property> Properties { get; set; }
        public DbSet<PropertyImage> PropertyImages { get; set; }
        public DbSet<VirtualTour> VirtualTours { get; set; }
        public DbSet<Deal> Deals { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<PricePrediction> PricePredictions { get; set; }
        public DbSet<DeveloperCompany> DeveloperCompanies { get; set; }
        public DbSet<CompanyProject> CompanyProjects { get; set; }
        public DbSet<CompanyReview> CompanyReviews { get; set; }
        public DbSet<CompanyAnalytics> CompanyAnalytics { get; set; }

        public DbSet<Community> Communities { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<SavedSearch> SavedSearches { get; set; }
        public DbSet<RecentlyViewed> RecentlyViewed { get; set; }
        public DbSet<AIRecommendation> AIRecommendations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Deal>()
                .HasOne(d => d.Buyer)
                .WithMany(u => u.BuyerDeals)
                .HasForeignKey(d => d.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Deal>()
                .HasOne(d => d.Seller)
                .WithMany(u => u.SellerDeals)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany(u => u.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Property>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<PricePrediction>()
                .Property(p => p.PredictedPrice)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Community>()
    .Property(c => c.AveragePricePerM2)
    .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<AIRecommendation>()
      .HasOne(a => a.User)
      .WithMany(u => u.AIRecommendations)
      .HasForeignKey(a => a.UserId)
      .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AIRecommendation>()
                .HasOne(a => a.Property)
                .WithMany(p => p.AIRecommendations)
                .HasForeignKey(a => a.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.User)
                .WithMany(u => u.Wishlists)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.Property)
                .WithMany(p => p.Wishlists)
                .HasForeignKey(w => w.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecentlyViewed>()
                .HasOne(r => r.User)
                .WithMany(u => u.RecentlyViewed)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RecentlyViewed>()
                .HasOne(r => r.Property)
                .WithMany(p => p.RecentlyViewed)
                .HasForeignKey(r => r.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SavedSearch>()
                .HasOne(s => s.User)
                .WithMany(u => u.SavedSearches)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
