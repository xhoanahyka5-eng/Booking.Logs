using Booking.Logs.Application.Abstractions.Persistence;
using Booking.Logs.Domain.Entities;
using Booking.Logs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Booking.Logs.Infrastructure.Persistence;

public class BookingEventRepository : IBookingEventRepository
{
    private readonly LogsDbContext _dbContext;

    public BookingEventRepository(LogsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> ExistsByEventIdAsync(string eventId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.BookingEventEntries
            .AsNoTracking()
            .AnyAsync(x => x.EventId == eventId, cancellationToken);
    }

    public async Task AddAsync(BookingEventEntry entry, CancellationToken cancellationToken = default)
    {
        _dbContext.BookingEventEntries.Add(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<BookingEventEntry> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? eventType = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.BookingEventEntries.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(eventType))
        {
            query = query.Where(x => x.EventType == eventType);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.OccurredAtUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }
}