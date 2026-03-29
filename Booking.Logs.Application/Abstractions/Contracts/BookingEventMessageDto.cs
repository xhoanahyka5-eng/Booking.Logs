namespace Booking.Logs.Application.Contracts;

public class BookingEventMessageDto
{
    public string EventId { get; set; } = default!;
    public string EventType { get; set; } = default!;
    public int BookingId { get; set; }
    public int PropertyId { get; set; }
    public string GuestId { get; set; } = default!;
    public string? HostId { get; set; }
    public string Status { get; set; } = default!;
    public DateTime OccurredAtUtc { get; set; }
}