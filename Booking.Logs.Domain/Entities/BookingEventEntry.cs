namespace Booking.Logs.Domain.Entities;

public class BookingEventEntry
{
    public int Id { get; set; }
    public string EventId { get; set; } = default!;
    public string EventType { get; set; } = default!;
    public int BookingId { get; set; }
    public int PropertyId { get; set; }
    public string GuestId { get; set; } = default!;
    public string? HostId { get; set; }
    public string Status { get; set; } = default!;
    public DateTime OccurredAtUtc { get; set; }
    public DateTime ConsumedAtUtc { get; set; } = DateTime.UtcNow;
    public string RawPayload { get; set; } = default!;
}