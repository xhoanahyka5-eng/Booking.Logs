using Booking.Logs.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Booking.Logs.Infrastructure.Data;

public class LogsDbContext : DbContext
{
    public LogsDbContext(DbContextOptions<LogsDbContext> options) : base(options)
    {
    }

    public DbSet<LogEntry> LogEntries => Set<LogEntry>();
    public DbSet<BookingEventEntry> BookingEventEntries => Set<BookingEventEntry>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LogEntry>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ExternalId).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Service).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Level).IsRequired().HasMaxLength(50);
            entity.Property(x => x.Message).IsRequired();
            entity.Property(x => x.UserId).HasMaxLength(100);
            entity.Property(x => x.TraceId).HasMaxLength(100);
            entity.Property(x => x.RawPayload).IsRequired();

            entity.HasIndex(x => x.ExternalId).IsUnique();
            entity.HasIndex(x => x.Level);
            entity.HasIndex(x => x.CreatedAtUtc);
            entity.HasIndex(x => x.TraceId);
        });
        modelBuilder.Entity<BookingEventEntry>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.EventId).IsRequired().HasMaxLength(100);
            entity.Property(x => x.EventType).IsRequired().HasMaxLength(100);
            entity.Property(x => x.GuestId).IsRequired().HasMaxLength(100);
            entity.Property(x => x.HostId).HasMaxLength(100);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
            entity.Property(x => x.RawPayload).IsRequired();

            entity.HasIndex(x => x.EventId).IsUnique();
            entity.HasIndex(x => x.EventType);
            entity.HasIndex(x => x.BookingId);
            entity.HasIndex(x => x.OccurredAtUtc);
        });
        base.OnModelCreating(modelBuilder);
    }
}