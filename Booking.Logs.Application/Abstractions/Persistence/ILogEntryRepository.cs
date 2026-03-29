using Booking.Logs.Domain.Entities;

namespace Booking.Logs.Application.Abstractions.Persistence;

public interface ILogEntryRepository
{
    Task<bool> ExistsByExternalIdAsync(string externalId, CancellationToken cancellationToken = default);
    Task AddAsync(LogEntry logEntry, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<LogEntry> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? level = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LogEntry>> GetErrorsAsync(CancellationToken cancellationToken = default);
}