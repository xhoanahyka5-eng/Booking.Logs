namespace Booking.Logs.Application.Contracts;

public class LogMessageDto
{
    public string Id { get; set; } = default!;
    public string Service { get; set; } = default!;
    public string Level { get; set; } = default!;
    public string Message { get; set; } = default!;
    public string? Exception { get; set; }
    public string? UserId { get; set; }
    public string? TraceId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}