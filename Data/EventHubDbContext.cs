using EventHub.Data.Configurations;
using EventHub.Models;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Data;

public class EventHubDbContext : DbContext
{
    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<Badge> Badges { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseSqlServer(
            "Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new OrganizerProfileConfiguration());
        modelBuilder.ApplyConfiguration(new EventConfiguration());

        modelBuilder.Entity<Badge>(badge =>
        {
            badge.ToTable("Badges");
            badge.HasKey(b => b.BadgeNumber);
            badge.Property(b => b.IssueDate).IsRequired();
            badge.Property(b => b.Tier).HasConversion<string>().HasMaxLength(20).IsRequired();

            badge.HasOne(b => b.Attendee)
                 .WithOne(a => a.Badge)
                 .HasForeignKey<Badge>(b => b.AttendeeId)
                 .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
