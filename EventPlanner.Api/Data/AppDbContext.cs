using Microsoft.EntityFrameworkCore;
using EventPlanner.Api.Entities;

namespace EventPlanner.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Rsvp> Rsvps { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<CalendarIntegration> CalendarIntegrations { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {

            // Event -> Organizer (User)
            builder.Entity<Event>()
                .HasOne(e => e.Organizer)
                .WithMany(u => u.OrganizedEvents)
                .HasForeignKey(e => e.OrganizerId)
                .OnDelete(DeleteBehavior.Cascade);

            // RSVP index
            builder.Entity<Rsvp>()
                .HasIndex(r => new { r.EventId, r.UserId });

            // User configuration
            builder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Email).HasMaxLength(256).IsRequired();
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(u => u.LastName).HasMaxLength(100).IsRequired();
                entity.Property(u => u.CreatedAt).IsRequired();
            });

            builder.Entity<Event>(entity =>
            {
                entity.Property(e => e.Title).HasMaxLength(250);
                entity.Property(e => e.Location).HasMaxLength(250);
            });

            builder.Entity<Attachment>(entity =>
            {
                entity.Property(a => a.FileName).HasMaxLength(255);
            });

            builder.Entity<Guest>(entity =>
            {
                entity.Property(g => g.Email).HasMaxLength(320);
                entity.Property(g => g.Name).HasMaxLength(200);
            });
        }
    }
}
