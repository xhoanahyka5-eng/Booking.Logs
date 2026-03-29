using Booking.Logs.Domain.Entities;

namespace Booking.Logs.Application.Abstractions.Persistence;

public interface IBookingEventRepository
{
    Task<bool> ExistsByEventIdAsync(string eventId, CancellationToken cancellationToken = default);
    Task AddAsync(BookingEventEntry entry, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<BookingEventEntry> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? eventType = null,
        CancellationToken cancellationToken = default);
}