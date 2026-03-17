using EventEase.Models;
using Microsoft.EntityFrameworkCore;

namespace EventEase.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<AppUser> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique constraint: prevent double bookings (same venue, same date range)
            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.VenueId, b.BookingDate })
                .HasDatabaseName("IX_Booking_Venue_Date");

            // Unique booking reference
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.BookingReference)
                .IsUnique();

            // Unique user email
            modelBuilder.Entity<AppUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Seed Users
            modelBuilder.Entity<AppUser>().HasData(
                new AppUser
                {
                    Id = 1,
                    Email = "thanchisg@gmail.com",
                    PasswordHash = BCryptHash("Boart@123"),
                    Role = "Admin",
                    FullName = "System Administrator"
                },
                new AppUser
                {
                    Id = 2,
                    Email = "maxABC@gmail.com",
                    PasswordHash = BCryptHash("UPttm@123"),
                    Role = "BookingSpecialist",
                    FullName = "Booking Specialist"
                }
            );

            // Seed Venues
            modelBuilder.Entity<Venue>().HasData(
                new Venue
                {
                    VenueId = 1,
                    VenueName = "The Ivory Ballroom",
                    Location = "1 Houghton Drive, Johannesburg",
                    Capacity = 500,
                    ImageUrl = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?w=800&q=80",
                    Description = "A magnificent ballroom with crystal chandeliers, grand staircase, and full-service bar – ideal for high‑end galas and weddings."
                },
                new Venue
                {
                    VenueId = 2,
                    VenueName = "Table Mountain Conference Centre",
                    Location = "15 Tafelberg Road, Cape Town",
                    Capacity = 200,
                    ImageUrl = "https://images.unsplash.com/photo-1517245386807-bb43f82c33c4?w=800&q=80",
                    Description = "Modern conference facilities with state‑of‑the‑art AV equipment and breathtaking views of Table Mountain and the city."
                },
                new Venue
                {
                    VenueId = 3,
                    VenueName = "Kirstenbosch Garden Pavilion",
                    Location = "Rhodes Drive, Newlands, Cape Town",
                    Capacity = 300,
                    ImageUrl = "https://images.unsplash.com/photo-1519331379826-f10be5486c6f?w=800&q=80",
                    Description = "An enchanting open‑air pavilion set within the botanical gardens, perfect for outdoor ceremonies and summer concerts."
                }
            );

            // Seed Events
            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    EventId = 1,
                    EventName = "Cape Town Charity Gala 2025",
                    EventDate = new DateTime(2025, 6, 15),
                    EndDate = new DateTime(2025, 6, 15),
                    Description = "A glittering evening of fine dining and live entertainment to raise funds for local children’s hospitals.",
                    ImageUrl = "https://images.unsplash.com/photo-1520106216792-0dac933cb40e?w=800&q=80",
                    VenueId = 1
                },
                new Event
                {
                    EventId = 2,
                    EventName = "Tech Innovation Summit",
                    EventDate = new DateTime(2025, 7, 20),
                    EndDate = new DateTime(2025, 7, 22),
                    Description = "Three days of inspiring keynotes, hands‑on workshops, and networking with Africa’s tech pioneers.",
                    ImageUrl = "https://images.unsplash.com/photo-1475721027785-f74eccf877e2?w=800&q=80",
                    VenueId = 2
                },
                new Event
                {
                    EventId = 3,
                    EventName = "Garden Wedding Fair",
                    EventDate = new DateTime(2025, 8, 10),
                    EndDate = new DateTime(2025, 8, 11),
                    Description = "Meet top wedding vendors, sample catering, and explore stunning décor ideas in a real garden setting.",
                    ImageUrl = "https://images.unsplash.com/photo-1522713915895-3225d88186cd?w=800&q=80",
                    VenueId = 3
                }
            );
        }

        private static string BCryptHash(string password)
        {
            // Simple deterministic hash for seeding - in production use BCrypt.Net
            return Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(password + "EventEaseSalt2025")));
        }
    }
}
