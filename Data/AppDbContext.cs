using Microsoft.EntityFrameworkCore;
using ResortBase.Models.Entities;

namespace ResortBase.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Accomodation> Accomodations => Set<Accomodation>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Callback> Callbacks => Set<Callback>();
        public DbSet<Subscriber> Subscribers => Set<Subscriber>();
        public DbSet<Promotion> Promotions => Set<Promotion>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Subscriber>().HasIndex(s => s.Email).IsUnique();

            modelBuilder.Entity<Booking>().HasOne(b => b.User).WithMany(u => u.Bookings).HasForeignKey(b => b.UserId);
            modelBuilder.Entity<Booking>().HasOne(b => b.Accomodation).WithMany(a => a.Bookings).HasForeignKey(b => b.AccomodationId);

            modelBuilder.Entity<Accomodation>().Property(a => a.Price).HasPrecision(10, 2);
            modelBuilder.Entity<Booking>().Property(b => b.TotalPrice).HasPrecision(10, 2);
        }
    }
}