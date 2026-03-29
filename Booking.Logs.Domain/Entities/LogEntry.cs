namespace Booking.Logs.Domain.Entities;

public class LogEntry
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = default!;
    public string Service { get; set; } = default!;
    public string Level { get; set; } = default!;
    public string Message { get; set; } = default!;
    public string? Exception { get; set; }
    public string? UserId { get; set; }
    public string? TraceId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ConsumedAtUtc { get; set; } = DateTime.UtcNow;
    public string RawPayload { get; set; } = default!;
}